using ARShooter.Core.Combat;
using UnityEngine;

namespace ARShooter.Targets
{
    /// <summary>Everything about a practice target: toughness, rhythm, where it may appear and how it shoots.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Target Tuning", fileName = "PracticeTarget")]
    public sealed class TargetTuning : ScriptableObject, ITargetCycleSettings
    {
        [Tooltip("Damage it takes to break it. The rifle does 10 per hit, the pistol 20.")]
        [SerializeField, Min(1f)] private float _health = 100f;

        [Header("Rhythm (seconds)")]
        [SerializeField, Min(0f)] private float _awaySeconds = 1.4f;
        [SerializeField, Min(0.05f)] private float _appearSeconds = 0.5f;

        [Tooltip("Shortest time it watches before warning.")]
        [SerializeField, Min(0f)] private float _watchSecondsMin = 1.2f;

        [Tooltip("Longest time it watches before warning.")]
        [SerializeField, Min(0f)] private float _watchSecondsMax = 2.4f;

        [Tooltip("How long it glows before it fires: your time to duck or step aside.")]
        [SerializeField, Min(0.1f)] private float _warningSeconds = 0.9f;

        [Tooltip("Shots before it leaves and comes back somewhere else.")]
        [SerializeField, Min(1)] private int _shotsBeforeMoving = 3;

        [Header("Where it appears (from the player)")]
        [Tooltip("Nearest and farthest distance, in metres.")]
        [SerializeField] private Vector2 _distance = new Vector2(1.8f, 3.6f);

        [Tooltip("Lowest and highest, in metres from the phone's height.")]
        [SerializeField] private Vector2 _height = new Vector2(-0.45f, 0.15f);

        [Tooltip("Most degrees to either side of where the player is facing.")]
        [SerializeField, Range(0f, 180f)] private float _maxAngle = 38f;

        [Tooltip("Room it keeps in front of a real wall or sofa, in metres.")]
        [SerializeField, Min(0f)] private float _clearance = 0.35f;

        [Header("Its shot")]
        [SerializeField, Min(0f)] private float _damage = 20f;

        [Tooltip("Metres per second. Slow enough to see coming.")]
        [SerializeField, Min(0.5f)] private float _boltSpeed = 5f;

        [Tooltip("How far a shot flies, in metres.")]
        [SerializeField, Min(1f)] private float _boltRange = 9f;

        [Tooltip("A shot this close behind a real surface counts as having hit it, in metres. Phone depth is a few " +
                 "centimetres off, so keep it above 0.15.")]
        [SerializeField, Min(0.02f)] private float _coverReach = 0.25f;

        [Header("Looks")]
        [Tooltip("Slow turn of the ring, in degrees per second.")]
        [SerializeField] private float _ringSpin = 40f;

        [Tooltip("Turn of the ring while it warns, in degrees per second.")]
        [SerializeField] private float _ringSpinWarning = 520f;

        [Tooltip("How far it floats up and down, in metres.")]
        [SerializeField, Min(0f)] private float _bob = 0.03f;

        public float Health => _health;
        public float AwaySeconds => _awaySeconds;
        public float AppearSeconds => _appearSeconds;
        public float WatchSecondsMin => _watchSecondsMin;
        public float WatchSecondsMax => _watchSecondsMax;
        public float WarningSeconds => _warningSeconds;
        public int ShotsBeforeMoving => _shotsBeforeMoving;
        public Vector2 Distance => _distance;
        public Vector2 Height => _height;
        public float MaxAngle => _maxAngle;
        public float Clearance => _clearance;
        public float Damage => _damage;
        public float BoltSpeed => _boltSpeed;
        public float BoltRange => _boltRange;
        public float CoverReach => _coverReach;
        public float RingSpin => _ringSpin;
        public float RingSpinWarning => _ringSpinWarning;
        public float Bob => _bob;
    }
}
