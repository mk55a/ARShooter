using System;
using ARShooter.Core.Combat;
using ARShooter.Core.Targets;
using UnityEngine;

namespace ARShooter.Player
{
    /// <summary>What the HUD needs to know about the player's health.</summary>
    public interface IPlayerHealth
    {
        float Current { get; }
        float Max { get; }
        bool IsOut { get; }

        /// <summary>The bearing the hit came from: 0 = in front, 90 = right, -90 = left, 180 = behind.</summary>
        event Action<float> Hit;
        event Action WentOut;
        event Action Returned;
    }

    /// <summary>Something that can be shot at: where it is, how big, and what a hit does.</summary>
    public interface IBoltTarget
    {
        Vector3 Position { get; }
        float HitRadius { get; }
        void TakeHit(float damage, Vector3 from);
    }

    /// <summary>
    /// The player's health. The player is where the phone is, so moving the phone really dodges. In solo
    /// practice losing all health is a short time-out, after which it is full again.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour, IPlayerHealth, IBoltTarget
    {
        [Tooltip("The AR camera (XR Origin > Camera Offset > Main Camera).")]
        [SerializeField] private Transform _phone;

        [Tooltip("Health and hit size (Tuning/PlayerTuning).")]
        [SerializeField] private PlayerTuning _tuning;

        private Health _health;
        private float _outLeft;

        public event Action<float> Hit;
        public event Action WentOut;
        public event Action Returned;

        public float Current => _health != null ? _health.Current : 0f;
        public float Max => _health != null ? _health.Max : 0f;
        public bool IsOut => _health != null && !_health.IsAlive;
        public Vector3 Position => _phone.position;
        public float HitRadius => _tuning.HitRadius;

        void Awake()
        {
            if (_phone == null) { Fail("Phone is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_tuning == null) { Fail("Tuning is empty: assign Tuning/PlayerTuning."); return; }
            _health = new Health(_tuning.MaxHealth);
        }

        void Update()
        {
            if (!IsOut) return;
            _outLeft -= Time.deltaTime;
            if (_outLeft > 0f) return;
            _health.Restore();
            Returned?.Invoke();
        }

        public void TakeHit(float damage, Vector3 from)
        {
            if (!enabled || IsOut) return;
            bool last = _health.Damage(damage);
            Hit?.Invoke(HitDirection.Bearing(_phone.forward, _phone.position, from));
            if (!last) return;
            _outLeft = _tuning.OutSeconds;
            WentOut?.Invoke();
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(PlayerHealth)}: {message}", this);
            enabled = false;
        }
    }
}
