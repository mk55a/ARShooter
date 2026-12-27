using ARShooter.Core.Scanning;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARShooter.Scanning
{
    /// <summary>How the guided scan is going, for the screens and the session.</summary>
    public interface IRoomScan
    {
        ScanStage Stage { get; }

        /// <summary>What is going wrong, if anything the player can fix.</summary>
        ScanProblem Problem { get; }

        bool FloorFound { get; }

        /// <summary>The phone has known its place at least once, so skipping leaves something to play with.</summary>
        bool CanSkip { get; }

        float ProgressOf(ScanStage stage);
        void Skip();
    }

    /// <summary>
    /// Reads what AR has found so far and feeds it to <see cref="RoomScan"/>. Landmark tracking results are only
    /// asked for until the scan is done, so they cost nothing during a fight.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RoomScanner : MonoBehaviour, IRoomScan
    {
        [Tooltip("How much is enough (Tuning/ScanTuning).")]
        [SerializeField] private ScanTuning _tuning;

        [Tooltip("The AR camera's transform: where the phone is.")]
        [SerializeField] private Transform _phone;

        [Tooltip("AR Plane Manager on the XR Origin: the surfaces found so far.")]
        [SerializeField] private ARPlaneManager _planes;

        [Tooltip("AR Point Cloud Manager on the XR Origin: the landmarks the phone is following.")]
        [SerializeField] private ARPointCloudManager _landmarks;

        private RoomScan _scan;
        private ScanHelp _help;
        private float _floorHeight;

        public ScanStage Stage => _scan != null ? _scan.Stage : ScanStage.Floor;
        public ScanProblem Problem => _help != null ? _help.Shown : ScanProblem.None;
        public bool FloorFound => _scan != null && _scan.FloorFound;
        public bool CanSkip { get; private set; }

        public float ProgressOf(ScanStage stage) => _scan != null ? _scan.ProgressOf(stage) : 0f;

        public void Skip()
        {
            if (CanSkip) _scan?.Skip();
        }

        void Awake()
        {
            if (_tuning == null) { Fail("Tuning is empty: assign Tuning/ScanTuning."); return; }
            if (_phone == null) { Fail("Phone is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_planes == null || _landmarks == null)
            {
                Fail("Planes and Landmarks must be set: both managers are on the XR Origin.");
                return;
            }

            _scan = new RoomScan(_tuning);
            _help = new ScanHelp(_tuning);
        }

        void Update()
        {
            if (_scan.Stage == ScanStage.Done)
            {
                if (_landmarks.enabled) _landmarks.enabled = false;
                return;
            }

            bool tracking = ARSession.state == ARSessionState.SessionTracking;
            CanSkip |= tracking;
            _help.Tick(Time.deltaTime, tracking ? ScanProblem.None : ProblemNow());

            var reading = new ScanReading { Tracking = tracking, Position = _phone.position, Forward = _phone.forward };
            if (tracking)
            {
                reading.FloorArea = LargestFloor();
                if (_scan.Stage == ScanStage.Details) reading.DetailPoints = CountDetails();
            }

            _scan.Tick(Time.deltaTime, reading);
        }

        private float LargestFloor()
        {
            float largest = 0f;
            foreach (ARPlane plane in _planes.trackables)
            {
                if (plane.alignment != PlaneAlignment.HorizontalUp || plane.subsumedBy != null) continue;
                float height = plane.center.y;
                if (_phone.position.y - height < _tuning.FloorBelowPhone) continue;
                float area = plane.size.x * plane.size.y;
                if (area <= largest) continue;
                largest = area;
                _floorHeight = height;
            }

            if (largest <= 0f) _floorHeight = float.NegativeInfinity;
            return largest;
        }

        /// <summary>Counts landmarks in front of the phone that are not on the floor.</summary>
        private int CountDetails()
        {
            int count = 0;
            float lowest = _floorHeight + _tuning.DetailAboveFloor;
            Vector3 from = _phone.position;
            Vector3 forward = _phone.forward;
            foreach (ARPointCloud cloud in _landmarks.trackables)
            {
                if (!cloud.positions.HasValue) continue;
                NativeSlice<Vector3> points = cloud.positions.Value;
                Transform space = cloud.transform;
                for (int i = 0; i < points.Length; i++)
                {
                    Vector3 point = space.TransformPoint(points[i]);
                    if (point.y < lowest) continue;
                    Vector3 to = point - from;
                    float along = Vector3.Dot(to, forward);
                    if (along > 0f && along * along > 0.5f * to.sqrMagnitude) count++;   // within 45 degrees of the centre
                }
            }

            return count;
        }

        private static ScanProblem ProblemNow()
        {
            switch (ARSession.notTrackingReason)
            {
                case NotTrackingReason.ExcessiveMotion: return ScanProblem.TooFast;
                case NotTrackingReason.InsufficientLight: return ScanProblem.TooDark;
                case NotTrackingReason.InsufficientFeatures: return ScanProblem.TooPlain;
                default: return ScanProblem.None;
            }
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(RoomScanner)}: {message}", this);
            enabled = false;
        }
    }
}
