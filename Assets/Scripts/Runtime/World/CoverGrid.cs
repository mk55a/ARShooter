using ARShooter.Core.Session;
using ARShooter.Session;
using ARShooter.Targets;
using UnityEngine;

namespace ARShooter.World
{
    /// <summary>
    /// Drives the cyan grid on the surfaces the phone has found: fully visible while scanning, gone while
    /// fighting (the room should look like your room), and a short ripple where a shot was stopped.
    /// The look is in Art/Shaders/CoverGrid; this only sets its global values.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CoverGrid : MonoBehaviour
    {
        private static readonly int Strength = Shader.PropertyToID("_CoverGridStrength");
        private static readonly int Ripple = Shader.PropertyToID("_CoverGridRipple");

        [Tooltip("Component that knows which screen is up (SoloSession on App).")]
        [SerializeField] private MonoBehaviour _session;

        [Tooltip("The target whose stopped shots make a ripple.")]
        [SerializeField] private PracticeTarget _target;

        [Tooltip("How quickly the grid fades in and out (1/s).")]
        [SerializeField, Min(0.1f)] private float _fadeRate = 4f;

        [Tooltip("How quickly a ripple fades (1/s).")]
        [SerializeField, Min(0.1f)] private float _rippleFadeRate = 3f;

        private ISoloSession _solo;
        private float _strength;
        private Vector4 _ripple;

        void Awake()
        {
            _solo = _session as ISoloSession;
            if (_solo != null && _target != null) return;
            Debug.LogError($"{nameof(CoverGrid)}: Session needs a component that implements ISoloSession (SoloSession), " +
                           "and Target must be set.", this);
            enabled = false;
        }

        void OnEnable()
        {
            if (_target != null) _target.ShotBlocked += OnBlocked;
        }

        void OnDisable()
        {
            if (_target != null) _target.ShotBlocked -= OnBlocked;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float wanted = _solo.Step == SoloStep.Scan ? 1f : 0f;
            _strength = Mathf.Lerp(wanted, _strength, Mathf.Exp(-_fadeRate * dt));
            _ripple.w *= Mathf.Exp(-_rippleFadeRate * dt);
            Shader.SetGlobalFloat(Strength, _strength);
            Shader.SetGlobalVector(Ripple, _ripple);
        }

        private void OnBlocked(Vector3 point, Vector3 normal) => _ripple = new Vector4(point.x, point.y, point.z, 1f);

        void OnValidate() => _session = InterfaceField.Resolve<ISoloSession>(_session);
    }
}
