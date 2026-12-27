using ARShooter.Shots;
using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.Effects
{
    /// <summary>
    /// Muzzle flash, bullet streak and impact sparks for every shot, from three shared world-space particle
    /// systems. Each shot only calls Emit with a struct, so nothing is spawned or pooled and nothing is
    /// allocated. The streak is one stretched particle that flies from the barrel and dies exactly at the hit.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShotEffects : MonoBehaviour
    {
        [Tooltip("The gun to listen to (GunController).")]
        [SerializeField] private MonoBehaviour _gun;

        [Tooltip("Billboard particle system for the flash (world space, emission off).")]
        [SerializeField] private ParticleSystem _muzzleFlash;

        [Tooltip("Stretched-billboard particle system for the bullet streak (world space, emission off).")]
        [SerializeField] private ParticleSystem _tracer;

        [Tooltip("Stretched-billboard particle system with gravity for sparks (world space, emission off).")]
        [SerializeField] private ParticleSystem _impact;

        [Tooltip("Makes every gun's flash this many times bigger. The guns hide the middle of it, so it has to reach past them.")]
        [SerializeField, Min(0.1f)] private float _flashScale = 2.6f;

        [Tooltip("How long the flash lasts, in seconds.")]
        [SerializeField, Min(0.01f)] private float _flashLifetime = 0.05f;

        [Tooltip("Spark speed range, in m/s.")]
        [SerializeField] private Vector2 _sparkSpeed = new Vector2(1.5f, 4f);

        [Tooltip("Spark lifetime range, in seconds.")]
        [SerializeField] private Vector2 _sparkLifetime = new Vector2(0.15f, 0.35f);

        [Tooltip("0 = sparks fly straight off the surface, 1 = in any direction.")]
        [SerializeField, Range(0f, 1f)] private float _sparkScatter = 0.6f;

        private IGunReadout _readout;

        void Awake()
        {
            _readout = _gun as IGunReadout;
            if (_readout == null) { Fail("Gun needs a component that implements IGunReadout (GunController)."); return; }
            if (_muzzleFlash == null || _tracer == null || _impact == null)
            {
                Fail("Muzzle Flash, Tracer and Impact must all be set (children of Shot Effects).");
            }
        }

        void OnEnable()
        {
            if (_readout != null) _readout.Fired += OnFired;
        }

        void OnDisable()
        {
            if (_readout != null) _readout.Fired -= OnFired;
        }

        private void OnFired(ShotInfo shot)
        {
            WeaponDefinition weapon = shot.Weapon;
            Vector3 path = shot.End - shot.Muzzle;
            float distance = path.magnitude;
            Vector3 direction = distance > 0.0001f ? path / distance : Vector3.forward;

            var flash = new ParticleSystem.EmitParams
            {
                position = shot.Muzzle,
                velocity = Vector3.zero,
                startSize = weapon.MuzzleFlashSize * _flashScale,
                startLifetime = _flashLifetime,
                rotation = Random.Range(0f, 360f),
                applyShapeToPosition = false,
            };
            _muzzleFlash.Emit(flash, 1);

            var tracer = new ParticleSystem.EmitParams
            {
                position = shot.Muzzle,
                velocity = direction * weapon.TracerSpeed,
                startLifetime = Mathf.Max(distance / weapon.TracerSpeed, 0.005f),
                applyShapeToPosition = false,
            };
            _tracer.Emit(tracer, 1);

            if (shot.Kind == ShotHitKind.None)
            {
                return;
            }

            Vector3 normal = shot.Normal.sqrMagnitude > 0f ? shot.Normal : -direction;
            for (int i = 0; i < weapon.ImpactSparks; i++)
            {
                Vector3 spray = Vector3.Slerp(normal, Random.onUnitSphere, _sparkScatter);
                if (Vector3.Dot(spray, normal) < 0f) spray = Vector3.Reflect(spray, normal);
                var spark = new ParticleSystem.EmitParams
                {
                    position = shot.End + normal * 0.005f,
                    velocity = spray.normalized * Random.Range(_sparkSpeed.x, _sparkSpeed.y),
                    startLifetime = Random.Range(_sparkLifetime.x, _sparkLifetime.y),
                    applyShapeToPosition = false,
                };
                _impact.Emit(spark, 1);
            }
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(ShotEffects)}: {message}", this);
            enabled = false;
        }

        void OnValidate() => _gun = InterfaceField.Resolve<IGunReadout>(_gun);
    }
}
