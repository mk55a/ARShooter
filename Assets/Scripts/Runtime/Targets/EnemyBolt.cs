using System;
using ARShooter.Core.Combat;
using ARShooter.Player;
using ARShooter.Shots;
using UnityEngine;

namespace ARShooter.Targets
{
    /// <summary>
    /// One slow, visible shot at the player. It ends when it reaches the phone, runs into the player's real
    /// furniture, or flies too far. One object is reused for every shot, so nothing is spawned.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyBolt : MonoBehaviour
    {
        [Tooltip("Optional: the trail behind the bolt, cleared before each shot.")]
        [SerializeField] private TrailRenderer _trail;

        private IBoltTarget _player;
        private ISurfaceProbe _room;
        private TargetTuning _tuning;
        private Vector3 _origin;
        private Vector3 _direction;
        private float _flown;

        /// <summary>A real surface stopped the shot: where, and which way the surface faces.</summary>
        public event Action<Vector3, Vector3> Blocked;

        public bool IsFlying => gameObject.activeSelf;

        public void Launch(Vector3 from, IBoltTarget player, ISurfaceProbe room, TargetTuning tuning)
        {
            _player = player;
            _room = room;
            _tuning = tuning;
            _origin = from;
            _direction = (player.Position - from).normalized;
            _flown = 0f;
            transform.SetPositionAndRotation(from, Quaternion.LookRotation(_direction));
            gameObject.SetActive(true);
            if (_trail != null) _trail.Clear();
        }

        public void Stop() => gameObject.SetActive(false);

        void Update()
        {
            Vector3 before = transform.position;
            float step = _tuning.BoltSpeed * Time.deltaTime;
            Vector3 after = before + _direction * step;
            _flown += step;

            Vector3 eye = _player.Position;
            Vector3 toBolt = after - eye;
            float boltDistance = toBolt.magnitude;
            if (boltDistance > 0.01f
                && _room.TryFindSurface(new Ray(eye, toBolt / boltDistance), boltDistance, out Vector3 point, out Vector3 normal,
                    out float surfaceDistance)
                && BoltMath.IsStoppedByCover(surfaceDistance, boltDistance, _tuning.CoverReach + step))
            {
                Stop();
                Blocked?.Invoke(point, normal);
                return;
            }

            transform.position = after;
            if (BoltMath.SegmentHitsSphere(before, after, eye, _player.HitRadius))
            {
                Stop();
                _player.TakeHit(_tuning.Damage, _origin);
            }
            else if (_flown >= _tuning.BoltRange)
            {
                Stop();
            }
        }
    }
}
