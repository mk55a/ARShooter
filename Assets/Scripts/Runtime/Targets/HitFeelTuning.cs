using UnityEngine;

namespace ARShooter.Targets
{
    /// <summary>How landing a shot feels: the knock, the flash, the marker and the sounds, all in one place.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Hit Feel Tuning", fileName = "HitFeel")]
    public sealed class HitFeelTuning : ScriptableObject
    {
        [Header("Knock (the target jolts back)")]
        [Tooltip("How far one hit pushes it away from you, in metres.")]
        [SerializeField, Min(0f)] private float _knockDistance = 0.07f;

        [Tooltip("The most that rapid hits can push it, in metres.")]
        [SerializeField, Min(0f)] private float _knockLimit = 0.14f;

        [Tooltip("How fast it springs back (1/s). Higher = snappier.")]
        [SerializeField, Min(0.1f)] private float _knockReturnRate = 13f;

        [Tooltip("How far it tips over at the full push, in degrees. Its top leans away from you.")]
        [SerializeField, Range(0f, 90f)] private float _knockTilt = 32f;

        [Header("Flash")]
        [Tooltip("Glow at the moment of a hit. Nearly white, so it differs from the orange warning before it fires.")]
        [SerializeField, ColorUsage(false, true)] private Color _flash = new Color(3f, 3f, 3f);

        [Tooltip("How fast the flash fades (1/s).")]
        [SerializeField, Min(0.1f)] private float _flashFadeRate = 11f;

        [Header("Sparks")]
        [Tooltip("Orange sparks where a hit lands.")]
        [SerializeField, Min(0)] private int _hitSparks = 14;

        [Header("Hit marker (the X at the crosshair)")]
        [Tooltip("Seconds it shows after a hit.")]
        [SerializeField, Min(0.02f)] private float _markerSeconds = 0.22f;

        [Tooltip("Seconds it shows after the hit that breaks the target.")]
        [SerializeField, Min(0.02f)] private float _markerBreakSeconds = 0.5f;

        [Header("Sounds")]
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _breakClip;

        [Tooltip("The target's own shot.")]
        [SerializeField] private AudioClip _targetFireClip;

        [Tooltip("Pitch of the hit sound on a full-health target. 1 = as made.")]
        [SerializeField, Range(0.5f, 2f)] private float _firstHitPitch = 0.9f;

        [Tooltip("Pitch of the hit sound just before it breaks. Higher than the first, so you hear it getting weak.")]
        [SerializeField, Range(0.5f, 3f)] private float _lastHitPitch = 1.7f;

        public float KnockDistance => _knockDistance;
        public float KnockLimit => _knockLimit;
        public float KnockReturnRate => _knockReturnRate;
        public float KnockTilt => _knockTilt;
        public Color Flash => _flash;
        public float FlashFadeRate => _flashFadeRate;
        public int HitSparks => _hitSparks;
        public float MarkerSeconds => _markerSeconds;
        public float MarkerBreakSeconds => _markerBreakSeconds;
        public AudioClip HitClip => _hitClip;
        public AudioClip BreakClip => _breakClip;
        public AudioClip TargetFireClip => _targetFireClip;
        public float FirstHitPitch => _firstHitPitch;
        public float LastHitPitch => _lastHitPitch;
    }
}
