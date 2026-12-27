using UnityEngine;

namespace ARShooter.Targets
{
    /// <summary>Orange sparks when the target breaks or its shot hits the player's furniture. One shared particle system.</summary>
    [DisallowMultipleComponent]
    public sealed class TargetEffects : MonoBehaviour
    {
        [Tooltip("The target to listen to.")]
        [SerializeField] private PracticeTarget _target;

        [Tooltip("Stretched-billboard particle system (world space, emission off).")]
        [SerializeField] private ParticleSystem _sparks;

        [SerializeField, Min(0)] private int _breakSparks = 70;
        [SerializeField, Min(0)] private int _blockSparks = 16;

        [Tooltip("Spark speed range, in m/s.")]
        [SerializeField] private Vector2 _speed = new Vector2(1f, 4.5f);

        [Tooltip("Spark lifetime range, in seconds.")]
        [SerializeField] private Vector2 _lifetime = new Vector2(0.2f, 0.6f);

        void Awake()
        {
            if (_target != null && _sparks != null) return;
            Debug.LogError($"{nameof(TargetEffects)}: Target and Sparks must both be set.", this);
            enabled = false;
        }

        void OnEnable()
        {
            if (_target == null) return;
            _target.Broken += OnBroken;
            _target.ShotBlocked += OnBlocked;
        }

        void OnDisable()
        {
            if (_target == null) return;
            _target.Broken -= OnBroken;
            _target.ShotBlocked -= OnBlocked;
        }

        private void OnBroken(Vector3 point) => Burst(point, Vector3.zero, _breakSparks);

        private void OnBlocked(Vector3 point, Vector3 normal) => Burst(point, normal, _blockSparks);

        private void Burst(Vector3 point, Vector3 normal, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = (Random.onUnitSphere + normal).normalized;
                var spark = new ParticleSystem.EmitParams
                {
                    position = point + direction * 0.02f,
                    velocity = direction * Random.Range(_speed.x, _speed.y),
                    startLifetime = Random.Range(_lifetime.x, _lifetime.y),
                    applyShapeToPosition = false,
                };
                _sparks.Emit(spark, 1);
            }
        }
    }
}
