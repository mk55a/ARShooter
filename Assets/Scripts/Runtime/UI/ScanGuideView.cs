using ARShooter.Core.Scanning;
using ARShooter.Scanning;
using ARShooter.Session;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.ARFoundation;

namespace ARShooter.UI
{
    /// <summary>
    /// The guided scan in UI/Menu/SoloMenu.uxml: one instruction at a time, a bar per step, a message when the
    /// phone is struggling, and at the end why that little was enough. All wording is in the UXML.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class ScanGuideView : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string CurrentClass = "scan-step--now";
        private const int Steps = (int)ScanStage.Done;
        private const int Problems = 4;

        [Tooltip("Component that knows how the scan is going (RoomScanner on App).")]
        [SerializeField] private MonoBehaviour _scan;

        [Tooltip("Component that runs the solo game (SoloSession on App).")]
        [SerializeField] private MonoBehaviour _session;

        private readonly VisualElement[] _coach = new VisualElement[Steps];
        private readonly VisualElement[] _step = new VisualElement[Steps];
        private readonly VisualElement[] _fill = new VisualElement[Steps];
        private readonly VisualElement[] _help = new VisualElement[Problems];   // [0] stays empty: no problem, no message
        private readonly float[] _shownFill = { -1f, -1f, -1f };

        private IRoomScan _room;
        private ISoloSession _solo;
        private VisualElement _patchNote;
        private VisualElement _dotsNote;
        private VisualElement _done;
        private VisualElement _doneButtons;
        private VisualElement _doneWithFloor;
        private VisualElement _doneWithoutFloor;
        private VisualElement _why;
        private VisualElement _unsupported;
        private Button _skip;
        private bool _ready;
        private bool _shownSkip;
        private ScanStage _shownStage;
        private ScanProblem _shownProblem;

        void Awake()
        {
            _room = _scan as IRoomScan;
            _solo = _session as ISoloSession;
            if (_room == null) { Fail("Scan needs a component that implements IRoomScan (RoomScanner on App)."); return; }
            if (_solo == null) Fail("Session needs a component that implements ISoloSession (SoloSession on App).");
        }

        void OnEnable()
        {
            if (_room == null || _solo == null) return;
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            bool found = true;
            VisualElement Find(string name)
            {
                VisualElement element = root.Q(name);
                if (element != null) return element;
                Fail($"SoloMenu.uxml has no element named '{name}'.");
                found = false;
                return null;
            }

            for (int i = 0; i < Steps; i++)
            {
                _coach[i] = Find("scan-coach-" + i);
                _step[i] = Find("scan-step-" + i);
                _fill[i] = Find("scan-fill-" + i);
            }

            for (int i = 1; i < Problems; i++) _help[i] = Find("scan-help-" + i);
            _patchNote = Find("scan-note-patch");
            _dotsNote = Find("scan-note-dots");
            _done = Find("scan-done");
            _doneButtons = Find("scan-done-buttons");
            _doneWithFloor = Find("scan-done-floor");
            _doneWithoutFloor = Find("scan-done-nofloor");
            _why = Find("scan-why");
            _unsupported = Find("scan-unsupported");
            _skip = Find("scan-skip") as Button;
            var next = Find("scan-next") as Button;
            var why = Find("scan-why-open") as Button;
            var close = Find("scan-why-close") as Button;
            VisualElement whySafe = Find("scan-why-safe");
            if (!found) return;

            _skip.clicked += _room.Skip;
            next.clicked += _solo.Next;
            why.clicked += () => _why.RemoveFromClassList(HiddenClass);
            close.clicked += () => _why.AddToClassList(HiddenClass);
            SafeArea.Apply(whySafe);
            _ready = true;
            Show(_room.Stage, _room.Problem);
        }

        void OnDisable() => _ready = false;

        void Update()
        {
            if (!_ready || _solo.Step != Core.Session.SoloStep.Scan) return;
            if (ARSession.state == ARSessionState.Unsupported)
            {
                ShowUnsupported();
                return;
            }

            ScanStage stage = _room.Stage;
            ScanProblem problem = stage == ScanStage.Done ? ScanProblem.None : _room.Problem;
            if (stage != _shownStage || problem != _shownProblem || _room.CanSkip != _shownSkip) Show(stage, problem);
            for (int i = 0; i < Steps; i++)
            {
                float progress = _room.ProgressOf((ScanStage)i);
                if (Mathf.Abs(progress - _shownFill[i]) < 0.005f) continue;
                _shownFill[i] = progress;
                _fill[i].style.width = Length.Percent(progress * 100f);
            }
        }

        private void Show(ScanStage stage, ScanProblem problem)
        {
            _shownStage = stage;
            _shownProblem = problem;
            _shownSkip = _room.CanSkip;
            bool done = stage == ScanStage.Done;
            for (int i = 0; i < Steps; i++)
            {
                Set(_coach[i], i == (int)stage && problem == ScanProblem.None);
                _step[i].EnableInClassList(CurrentClass, i == (int)stage);
            }

            for (int i = 1; i < Problems; i++) Set(_help[i], i == (int)problem);
            Set(_patchNote, stage < ScanStage.Details);
            Set(_dotsNote, stage == ScanStage.Details);
            Set(_skip, !done && _shownSkip);
            Set(_done, done);
            Set(_doneButtons, done);
            Set(_doneWithFloor, _room.FloorFound);
            Set(_doneWithoutFloor, !_room.FloorFound);
        }

        private void ShowUnsupported()
        {
            for (int i = 0; i < Steps; i++) Set(_coach[i], false);
            for (int i = 1; i < Problems; i++) Set(_help[i], false);
            Set(_patchNote, false);
            Set(_dotsNote, false);
            Set(_skip, false);
            Set(_unsupported, true);
            _ready = false;   // nothing on this phone can change it
        }

        private static void Set(VisualElement element, bool shown) => element.EnableInClassList(HiddenClass, !shown);

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(ScanGuideView)}: {message}", this);
            enabled = false;
        }

        void OnValidate()
        {
            _scan = InterfaceField.Resolve<IRoomScan>(_scan);
            _session = InterfaceField.Resolve<ISoloSession>(_session);
        }
    }
}
