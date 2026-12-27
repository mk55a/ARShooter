using ARShooter.Core.Scanning;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARShooter.Scanning
{
    /// <summary>
    /// Shows the landmarks the phone is following as small dots while the player looks for details, so "look at
    /// something busy" has a visible answer: dots on a bookshelf, none on a blank wall.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class LandmarkDots : MonoBehaviour
    {
        [Tooltip("Component that knows how the scan is going (RoomScanner on App).")]
        [SerializeField] private MonoBehaviour _scan;

        [Tooltip("AR Point Cloud Manager on the XR Origin.")]
        [SerializeField] private ARPointCloudManager _landmarks;

        [Tooltip("The AR camera's transform.")]
        [SerializeField] private Transform _phone;

        [Tooltip("Dot size as a share of its distance, so near and far dots look equally big.")]
        [SerializeField, Range(0.002f, 0.1f)] private float _sizeByDistance = 0.022f;

        [Tooltip("How far each dot is pulled toward the phone (share of its distance), so the thing it sits on does not hide it.")]
        [SerializeField, Range(0f, 0.2f)] private float _pullForward = 0.04f;

        [SerializeField] private Color _color = new Color(0.5f, 0.86f, 1f);

        private IRoomScan _room;
        private ParticleSystem _dots;
        private ParticleSystem.Particle[] _buffer;
        private int _shown;

        void Awake()
        {
            _room = _scan as IRoomScan;
            _dots = GetComponent<ParticleSystem>();
            if (_room == null || _landmarks == null || _phone == null)
            {
                Debug.LogError($"{nameof(LandmarkDots)}: Scan needs a component that implements IRoomScan (RoomScanner), and " +
                               "Landmarks and Phone must be set.", this);
                enabled = false;
                return;
            }

            _buffer = new ParticleSystem.Particle[_dots.main.maxParticles];
        }

        void LateUpdate()
        {
            int count = _room.Stage == ScanStage.Details ? Fill() : 0;
            if (count == 0 && _shown == 0) return;
            _shown = count;
            _dots.SetParticles(_buffer, count);
        }

        private int Fill()
        {
            int count = 0;
            Vector3 eye = _phone.position;
            foreach (ARPointCloud cloud in _landmarks.trackables)
            {
                if (!cloud.positions.HasValue) continue;
                NativeSlice<Vector3> points = cloud.positions.Value;
                Transform space = cloud.transform;
                for (int i = 0; i < points.Length && count < _buffer.Length; i++)
                {
                    Vector3 position = Vector3.Lerp(space.TransformPoint(points[i]), eye, _pullForward);
                    ref ParticleSystem.Particle dot = ref _buffer[count++];
                    dot.position = position;
                    dot.velocity = Vector3.zero;
                    dot.startSize = Vector3.Distance(position, eye) * _sizeByDistance;
                    dot.startColor = _color;
                    dot.startLifetime = 1f;
                    dot.remainingLifetime = 1f;
                }
            }

            return count;
        }

        void OnValidate() => _scan = InterfaceField.Resolve<IRoomScan>(_scan);
    }
}
