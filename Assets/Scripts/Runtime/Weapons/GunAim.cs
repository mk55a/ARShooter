using ARShooter.Core.Weapons;
using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>Aiming down the sight, for the gun, its model and the HUD.</summary>
    public interface IGunAim
    {
        /// <summary>The player has aiming switched on. The sight can still be down, for example while walking.</summary>
        bool Wanted { get; }

        /// <summary>0 = at the hip, 1 = looking through the sight.</summary>
        float Amount { get; }

        /// <summary>What is left of the gun's spread right now (1 = all of it).</summary>
        float SpreadScale { get; }

        /// <summary>What is left of the gun's recoil right now (1 = all of it).</summary>
        float RecoilScale { get; }

        void Toggle();
    }

    /// <summary>
    /// Runs aiming: listens to the toggle, and lowers the sight while the player walks or reloads. Before the gun
    /// (order -50), so a shot uses this frame's aim.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed class GunAim : MonoBehaviour, IGunAim
    {
        [Tooltip("The gun (GunController on Player).")]
        [SerializeField] private MonoBehaviour _gun;

        [Tooltip("The AR camera (XR Origin > Camera Offset > Main Camera). It moves when the player does.")]
        [SerializeField] private Transform _phone;

        [Tooltip("Speed, accuracy and what counts as walking (Tuning/AimTuning).")]
        [SerializeField] private AimTuning _tuning;

        private readonly AimStance _stance = new AimStance();
        private readonly StepDetector _steps = new StepDetector();
        private IGunReadout _readout;

        public bool Wanted => _stance.Wanted;
        public float Amount => Mathf.SmoothStep(0f, 1f, _stance.Amount);
        public float SpreadScale => _tuning != null ? Mathf.Lerp(1f, _tuning.SpreadWhileAiming, Amount) : 1f;
        public float RecoilScale => _tuning != null ? Mathf.Lerp(1f, _tuning.RecoilWhileAiming, Amount) : 1f;

        void Awake()
        {
            _readout = _gun as IGunReadout;
            if (_readout == null) { Fail("Gun needs a component that implements IGunReadout (GunController)."); return; }
            if (_phone == null) { Fail("Phone is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_tuning == null) Fail("Tuning is empty: assign Tuning/AimTuning.");
        }

        void OnEnable()
        {
            if (_readout != null) _readout.WeaponChanged += OnWeaponChanged;
        }

        void OnDisable()
        {
            if (_readout != null) _readout.WeaponChanged -= OnWeaponChanged;
            _stance.Reset();
            _steps.Reset();
        }

        public void Toggle()
        {
            if (enabled) _stance.Toggle();
        }

        private void OnWeaponChanged() => _stance.Reset();

        void Update()
        {
            if (!_readout.IsReady) return;
            _steps.Tick(_phone.position, _phone.forward, Time.deltaTime, _tuning);
            _stance.Tick(Time.deltaTime, _steps.IsMoving, _readout.MagazineOut || _readout.IsReloading,
                _tuning.ComesBackUp, _tuning.RaiseSeconds);
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(GunAim)}: {message}", this);
            enabled = false;
        }

        void OnValidate() => _gun = InterfaceField.Resolve<IGunReadout>(_gun);
    }
}
