using ARShooter.Core.Session;
using ARShooter.Session;
using ARShooter.Weapons;
using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>
    /// The screens before a fight: scan the room, how to move, choose a gun. Only shows and hides what is in
    /// UI/Menu/SoloMenu.uxml and passes taps on to the session. Gun names and numbers come from the weapon
    /// assets, so changing a gun's tuning changes this screen too. What happens during the scan is ScanGuideView's job.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class SoloMenuView : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [Tooltip("Component that runs the solo game (SoloSession on App).")]
        [SerializeField] private MonoBehaviour _session;

        [Tooltip("The guns to choose from (Tuning/Weapons/Loadout).")]
        [SerializeField] private WeaponLoadout _loadout;

        private ISoloSession _solo;
        private VisualElement _scan;
        private VisualElement _moves;
        private VisualElement _guns;

        void Awake()
        {
            _solo = _session as ISoloSession;
            if (_solo == null) { Fail("Session needs a component that implements ISoloSession (SoloSession on App)."); return; }
            if (_loadout == null) Fail("Loadout is empty: assign Tuning/Weapons/Loadout.");
        }

        void OnEnable()
        {
            if (_solo == null || _loadout == null) return;
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;   // or it would swallow taps meant for the HUD below it
            _scan = root.Q("scan");
            _moves = root.Q("moves");
            _guns = root.Q("guns");
            VisualElement scanSafe = root.Q("scan-safe");
            VisualElement movesSafe = root.Q("moves-safe");
            VisualElement gunsSafe = root.Q("guns-safe");
            var movesNext = root.Q<Button>("moves-next");
            if (_scan == null || _moves == null || _guns == null || movesNext == null
                || scanSafe == null || movesSafe == null || gunsSafe == null)
            {
                Fail("SoloMenu.uxml is missing a named element (scan, moves, guns, moves-next, scan-safe, " +
                     "moves-safe, guns-safe).");
                return;
            }

            movesNext.clicked += _solo.Next;
            _solo.StepChanged += Show;
            SafeArea.Apply(scanSafe);
            SafeArea.Apply(movesSafe);
            SafeArea.Apply(gunsSafe);
            FillGuns();
            Show(_solo.Step);
        }

        void OnDisable()
        {
            if (_solo != null) _solo.StepChanged -= Show;
        }

        private void Show(SoloStep step)
        {
            _scan.EnableInClassList(HiddenClass, step != SoloStep.Scan);
            _moves.EnableInClassList(HiddenClass, step != SoloStep.Moves);
            _guns.EnableInClassList(HiddenClass, step != SoloStep.Guns);
        }

        /// <summary>Fills one card per gun. The layout has a fixed number of cards; spare ones stay hidden.</summary>
        private void FillGuns()
        {
            for (int i = 0; ; i++)
            {
                var card = _guns.Q<Button>("gun-" + i);
                if (card == null)
                {
                    if (i < _loadout.Count)
                    {
                        Debug.LogWarning($"{nameof(SoloMenuView)}: the loadout has {_loadout.Count} guns but SoloMenu.uxml " +
                                         $"has cards for {i}. Add a Button named gun-{i}.", this);
                    }

                    return;
                }

                bool used = i < _loadout.Count;
                card.EnableInClassList(HiddenClass, !used);
                if (!used) continue;

                WeaponDefinition weapon = _loadout.Get(i);
                card.Q<Label>("gun-name").text = weapon.DisplayName;
                card.Q<Label>("gun-line").text = weapon.Tagline;
                card.Q<Label>("gun-shots").text = weapon.MagazineSize + " shots";
                card.Q("gun-picture").style.backgroundImage = weapon.Picture;
                int index = i;
                card.clicked += () => _solo.ChooseGun(index);
            }
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(SoloMenuView)}: {message}", this);
            enabled = false;
        }

        void OnValidate() => _session = InterfaceField.Resolve<ISoloSession>(_session);
    }
}
