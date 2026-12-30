using ARShooter.Controls;
using ARShooter.Core.Session;
using ARShooter.Player;
using ARShooter.Session;
using ARShooter.Weapons;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARShooter.UI
{
    /// <summary>
    /// The fight HUD. The screen stays almost empty: the ammo reading hangs on the gun itself, health shows only
    /// after a hit, and a message appears only when there is something to do. The look lives in UI/Hud/Hud.uxml
    /// and Hud.uss; this only changes text and sizes when values change, so it builds no strings per frame.
    /// It also tells the touch input which screen points are buttons (<see cref="IPointerBlocker"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudView : MonoBehaviour, IPointerBlocker
    {
        private const string LowAmmoClass = "ammo--low";
        private const string HiddenClass = "hidden";
        private const string HealthLostClass = "health-part--lost";
        private const string HealthJustLostClass = "health-part--just-lost";
        private const string AimingClass = "aiming";
        private const int MaxCachedNumber = 999;

        private static readonly string[] Numbers = BuildNumbers();

        [Tooltip("The gun to show (GunController).")]
        [SerializeField] private MonoBehaviour _gun;

        [Tooltip("Component that runs aiming down the sight (GunAim on Player).")]
        [SerializeField] private MonoBehaviour _aim;

        [Tooltip("The AR camera, to turn the gun's spread angle into a crosshair size.")]
        [SerializeField] private Camera _aimCamera;

        [Tooltip("Component that knows where on the gun the reading is attached (GunViewModel on the Gun Rig).")]
        [SerializeField] private MonoBehaviour _readoutAnchor;

        [Tooltip("Component with the player's health (PlayerHealth on Player).")]
        [SerializeField] private MonoBehaviour _health;

        [Tooltip("Component that runs the solo game (SoloSession on App).")]
        [SerializeField] private MonoBehaviour _session;

        [Tooltip("Ammo turns orange at or below this fraction of the magazine.")]
        [SerializeField, Range(0f, 1f)] private float _lowAmmoFraction = 0.25f;

        [Tooltip("Smallest crosshair gap, in HUD pixels (reference 1920x1080).")]
        [SerializeField, Min(0f)] private float _minCrosshairSize = 28f;

        [Tooltip("Seconds the health plate stays after a hit.")]
        [SerializeField, Min(0f)] private float _healthShownSeconds = 4f;

        [Tooltip("How quickly the hit glow fades (1/s).")]
        [SerializeField, Min(0.1f)] private float _hitFadeRate = 2.2f;

        [Tooltip("Text shown while AR is still finding the room.")]
        [SerializeField] private string _scanningText = "Lost the room. Look around slowly";

        [Tooltip("Text shown if this phone cannot run AR.")]
        [SerializeField] private string _unsupportedText = "This phone does not support AR (ARCore)";

        [Header("Messages")]
        [SerializeField] private string _darkText = "Too dark. Turn on a light";
        [SerializeField] private string _plainText = "Point at something with more detail";
        [SerializeField] private string _fastText = "Move a little slower";
        [SerializeField] private string _reloadText = "Tilt down to reload";
        [SerializeField] private string _raiseText = "Raise the phone";
        [SerializeField] private string _outText = "You are out. Back in a moment";

        private IGunReadout _readout;
        private IGunAim _gunAim;
        private IReadoutAnchor _anchor;
        private IPlayerHealth _playerHealth;
        private ISoloSession _solo;
        private IGunCommands _commands;
        private UIDocument _document;
        private VisualElement _hud;
        private Button _ammoPlate;
        private Label _ammo;
        private Label _ammoMax;
        private VisualElement _ammoFill;
        private VisualElement _crosshair;
        private VisualElement _aimPoint;
        private Button _aimButton;
        private SightIcon _aimIcon;
        private Label _status;
        private VisualElement _statusPlate;
        private Button _prompt;
        private Label _promptText;
        private VisualElement _healthPlate;
        private Label _healthNumber;
        private VisualElement _healthParts;
        private HitIndicator _hit;
        private string _shownStatus;
        private string _shownPrompt;
        private int _shownRounds = -1;
        private int _shownMax = -1;
        private float _shownFill = -1f;
        private float _shownCrosshair = -1f;
        private Vector2 _shownAimPoint;
        private float _shownHealth;
        private float _healthLeft;
        private float _hitBearing;
        private float _hitStrength;

        void Awake()
        {
            _document = GetComponent<UIDocument>();
            _readout = _gun as IGunReadout;
            _commands = _gun as IGunCommands;
            if (_readout == null || _commands == null)
            {
                Fail("Gun needs a component that implements IGunReadout and IGunCommands (GunController).");
                return;
            }

            _gunAim = _aim as IGunAim;
            if (_gunAim == null) { Fail("Aim needs a component that implements IGunAim (GunAim on Player)."); return; }
            _anchor = _readoutAnchor as IReadoutAnchor;
            _playerHealth = _health as IPlayerHealth;
            _solo = _session as ISoloSession;
            if (_aimCamera == null) { Fail("Aim Camera is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_anchor == null) { Fail("Readout Anchor needs a component that implements IReadoutAnchor (GunViewModel)."); return; }
            if (_playerHealth == null) { Fail("Health needs a component that implements IPlayerHealth (PlayerHealth on Player)."); return; }
            if (_solo == null) Fail("Session needs a component that implements ISoloSession (SoloSession on App).");
        }

        void OnEnable()
        {
            if (!enabled || _solo == null) return;
            VisualElement root = _document.rootVisualElement;
            _hud = root.Q("hud");
            _ammoPlate = root.Q<Button>("ammo-plate");
            _ammo = root.Q<Label>("ammo");
            _ammoMax = root.Q<Label>("ammo-max");
            _ammoFill = root.Q("ammo-fill");
            _crosshair = root.Q("crosshair");
            _aimPoint = root.Q("aim-point");
            _aimButton = root.Q<Button>("aim");
            _aimIcon = root.Q<SightIcon>("aim-icon");
            _status = root.Q<Label>("status");
            _statusPlate = root.Q("status-plate");
            _prompt = root.Q<Button>("prompt");
            _promptText = root.Q<Label>("prompt-text");
            _healthPlate = root.Q("health-plate");
            _healthNumber = root.Q<Label>("health");
            _healthParts = root.Q("health-parts");
            VisualElement safe = root.Q("safe");
            _hit = root.Q<HitIndicator>("hit");
            if (_hud == null || _ammoPlate == null || _ammo == null || _ammoMax == null || _ammoFill == null || _crosshair == null
                || _status == null || _statusPlate == null || _prompt == null || _promptText == null || _healthPlate == null
                || _healthNumber == null || _healthParts == null || _hit == null || safe == null
                || _aimPoint == null || _aimButton == null || _aimIcon == null)
            {
                Fail("Hud.uxml is missing a named element (hud, ammo-plate, ammo, ammo-max, ammo-fill, crosshair, status, " +
                     "status-plate, prompt, prompt-text, health-plate, health, health-parts, hit, safe, aim-point, aim, aim-icon). Assign UI/Hud/Hud.uxml.");
                return;
            }

            _shownHealth = _playerHealth.Max;
            _prompt.clicked += _commands.RequestReload;
            // On touch, not on release: aiming has to react at once. TrickleDown, because Button keeps the event to itself.
            _aimButton.RegisterCallback<PointerDownEvent>(OnAimPressed, TrickleDown.TrickleDown);
            _ammoPlate.clicked += _solo.ReturnToGuns;
            _solo.StepChanged += OnStepChanged;
            _playerHealth.Hit += OnHit;
            _playerHealth.Returned += OnReturned;
            _healthPlate.AddToClassList(HiddenClass);
            OnStepChanged(_solo.Step);
            SafeArea.Apply(safe);
        }

        void OnDisable()
        {
            if (_solo == null || _prompt == null) return;
            _prompt.clicked -= _commands.RequestReload;
            _aimButton.UnregisterCallback<PointerDownEvent>(OnAimPressed, TrickleDown.TrickleDown);
            _ammoPlate.clicked -= _solo.ReturnToGuns;
            _solo.StepChanged -= OnStepChanged;
            _playerHealth.Hit -= OnHit;
            _playerHealth.Returned -= OnReturned;
        }

        private void OnStepChanged(SoloStep step) => _hud.EnableInClassList(HiddenClass, step != SoloStep.Fight);

        private void OnAimPressed(PointerDownEvent press) => _gunAim.Toggle();

        private void OnHit(float bearing)
        {
            _hitBearing = bearing;
            _hitStrength = 1f;
            ShowHealth();
        }

        private void OnReturned() => ShowHealth();

        private void ShowHealth()
        {
            float now = _playerHealth.Current;
            float max = _playerHealth.Max;
            _healthNumber.text = Number(Mathf.CeilToInt(now));
            int parts = _healthParts.childCount;
            for (int i = 0; i < parts; i++)
            {
                float threshold = max * i / parts;
                _healthParts[i].EnableInClassList(HealthLostClass, now <= threshold && _shownHealth <= threshold);
                _healthParts[i].EnableInClassList(HealthJustLostClass, now <= threshold && _shownHealth > threshold);
            }

            _shownHealth = now;
            _healthLeft = _healthShownSeconds;
            _healthPlate.RemoveFromClassList(HiddenClass);
        }

        // After the gun has moved this frame, so the reading does not trail behind it.
        void LateUpdate()
        {
            // A gun that failed its own setup checks has no state to read; its error already names the cause.
            if (_solo.Step != SoloStep.Fight || !_readout.IsReady) return;

            float dt = Time.deltaTime;
            _hitStrength *= Mathf.Exp(-_hitFadeRate * dt);
            _hit.Show(_hitBearing, _hitStrength > 0.02f ? _hitStrength : 0f);
            if (_healthLeft > 0f)
            {
                _healthLeft -= dt;
                if (_healthLeft <= 0f) _healthPlate.AddToClassList(HiddenClass);
            }

            ShowStatus(StatusNow());
            ShowPrompt(PromptNow());

            int rounds = _readout.Rounds;
            int max = _readout.MagazineSize;
            if (rounds != _shownRounds || max != _shownMax)
            {
                _shownRounds = rounds;
                _shownMax = max;
                _ammo.text = Number(rounds);
                _ammoMax.text = Number(max);
                _hud.EnableInClassList(LowAmmoClass, rounds <= Mathf.FloorToInt(max * _lowAmmoFraction));
            }

            float fill = _readout.IsReloading ? _readout.ReloadProgress : (float)rounds / max;
            if (!Mathf.Approximately(fill, _shownFill))
            {
                _shownFill = fill;
                _ammoFill.style.width = Length.Percent(fill * 100f);
            }

            ShowAim();
            float size = CrosshairSize(_readout.SpreadDegrees);
            if (Mathf.Abs(size - _shownCrosshair) > 0.5f)
            {
                _shownCrosshair = size;
                _crosshair.style.width = size;
                _crosshair.style.height = size;
            }

            _crosshair.EnableInClassList(HiddenClass, _readout.MagazineOut);
            _ammoPlate.EnableInClassList(HiddenClass, _readout.MagazineOut);
            if (!_readout.MagazineOut)
            {
                // The HUD fills the screen, so a share of the camera's view is the same share of the HUD.
                Vector3 view = _aimCamera.WorldToViewportPoint(_anchor.ReadoutPosition);
                _ammoPlate.style.left = Length.Percent(view.x * 100f);
                _ammoPlate.style.top = Length.Percent((1f - view.y) * 100f);
            }
        }

        /// <summary>Moves the crosshair to where recoil has pushed the aim, and swaps it for the dot in the sight.</summary>
        private void ShowAim()
        {
            Vector3 view = _aimCamera.WorldToViewportPoint(_aimCamera.transform.position + _readout.AimDirection);
            var point = new Vector2((view.x - 0.5f) * 100f, (0.5f - view.y) * 100f);
            if ((point - _shownAimPoint).sqrMagnitude > 0.0001f)
            {
                _shownAimPoint = point;
                _aimPoint.style.translate = new Translate(Length.Percent(point.x), Length.Percent(point.y));
            }

            bool up = _gunAim.Amount > 0.5f;
            _hud.EnableInClassList(AimingClass, up);
            _aimIcon.Show(_gunAim.Wanted, _gunAim.Wanted && !up);
        }

        private string StatusNow()
        {
            if (_playerHealth.IsOut) return _outText;
            ARSessionState state = ARSession.state;
            if (state == ARSessionState.Unsupported) return _unsupportedText;
            if (state == ARSessionState.SessionTracking || state == ARSessionState.None) return null;
            switch (ARSession.notTrackingReason)
            {
                case NotTrackingReason.InsufficientLight: return _darkText;
                case NotTrackingReason.InsufficientFeatures: return _plainText;
                case NotTrackingReason.ExcessiveMotion: return _fastText;
                default: return _scanningText;
            }
        }

        private string PromptNow()
        {
            if (_playerHealth.IsOut || _readout.IsReloading) return null;
            if (_readout.MagazineOut) return _raiseText;
            return _readout.Rounds == 0 ? _reloadText : null;
        }

        private void ShowStatus(string text)
        {
            if (text == _shownStatus) return;
            _shownStatus = text;
            _statusPlate.EnableInClassList(HiddenClass, text == null);
            _status.text = text;
        }

        private void ShowPrompt(string text)
        {
            if (text == _shownPrompt) return;
            _shownPrompt = text;
            _prompt.EnableInClassList(HiddenClass, text == null);
            _promptText.text = text;
        }

        public bool IsOverControl(Vector2 screenPosition)
        {
            IPanel panel = _document != null ? _document.rootVisualElement?.panel : null;
            if (panel == null) return false;

            // Screen space has y up from the bottom; panels have y down from the top.
            var flipped = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(panel, flipped);
            // The document's own root containers are pickable, so ask for a button specifically.
            VisualElement picked = panel.Pick(panelPosition);
            return picked != null && (picked is Button || picked.GetFirstAncestorOfType<Button>() != null);
        }

        /// <summary>Crosshair box size in panel pixels so its edge sits where the spread cone meets the screen.</summary>
        private float CrosshairSize(float spreadDegrees)
        {
            float panelHeight = _document.rootVisualElement.layout.height;
            if (float.IsNaN(panelHeight) || panelHeight <= 0f) return _minCrosshairSize;
            // On a phone AR replaces the projection with the real camera's, and fieldOfView does not follow it.
            float edge = Mathf.Tan(spreadDegrees * Mathf.Deg2Rad) * _aimCamera.projectionMatrix.m11 * (panelHeight * 0.5f);
            return Mathf.Max(_minCrosshairSize, edge * 2f);
        }

        private static string Number(int value) =>
            value >= 0 && value <= MaxCachedNumber ? Numbers[value] : value.ToString();

        private static string[] BuildNumbers()
        {
            var numbers = new string[MaxCachedNumber + 1];
            for (int i = 0; i < numbers.Length; i++) numbers[i] = i.ToString();
            return numbers;
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(HudView)}: {message}", this);
            enabled = false;
        }

        void OnValidate()
        {
            _gun = InterfaceField.Resolve<IGunReadout>(_gun);
            _aim = InterfaceField.Resolve<IGunAim>(_aim);
            _readoutAnchor = InterfaceField.Resolve<IReadoutAnchor>(_readoutAnchor);
            _health = InterfaceField.Resolve<IPlayerHealth>(_health);
            _session = InterfaceField.Resolve<ISoloSession>(_session);
        }
    }
}
