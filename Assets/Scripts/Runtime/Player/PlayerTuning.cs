using UnityEngine;

namespace ARShooter.Player
{
    /// <summary>How much the player can take, and how big a target the phone is.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Player Tuning", fileName = "PlayerTuning")]
    public sealed class PlayerTuning : ScriptableObject
    {
        [Tooltip("Health at the start and after getting back up.")]
        [SerializeField, Min(1f)] private float _maxHealth = 100f;

        [Tooltip("A shot passing this close to the phone hits you, in metres. Bigger = harder to dodge.")]
        [SerializeField, Min(0.02f)] private float _hitRadius = 0.17f;

        [Tooltip("Practice only: seconds you are out after losing all health.")]
        [SerializeField, Min(0f)] private float _outSeconds = 3f;

        public float MaxHealth => _maxHealth;
        public float HitRadius => _hitRadius;
        public float OutSeconds => _outSeconds;
    }
}
