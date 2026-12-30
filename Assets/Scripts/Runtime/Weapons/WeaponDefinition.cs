using ARShooter.Core.Weapons;
using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>
    /// Everything that makes one gun feel different: trigger, magazine, damage, accuracy, kick, effects and
    /// sound. A new gun is a new asset plus a view model prefab, no code. Core logic reads it through
    /// <see cref="IWeaponSettings"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "ARShooter/Weapon Definition", fileName = "Weapon_New")]
    public sealed class WeaponDefinition : ScriptableObject, IWeaponSettings, IRecoilSettings
    {
        [Header("Identity")]
        [Tooltip("Name shown on the HUD.")]
        [SerializeField] private string _displayName = "Rifle";

        [Tooltip("One short line on the gun choice screen: what this gun does differently.")]
        [SerializeField] private string _tagline = "";

        [Tooltip("Side view for the gun choice screen, on a see-through background.")]
        [SerializeField] private Texture2D _picture;

        [Header("Trigger and magazine")]
        [Tooltip("Automatic: holding keeps firing. Semi-automatic: one shot per tap.")]
        [SerializeField] private FireMode _fireMode = FireMode.Automatic;

        [Tooltip("Shots per minute while held (automatic), or the fastest tap rate (semi). 600 = 10 shots a second.")]
        [SerializeField, Min(1f)] private float _roundsPerMinute = 600f;

        [Tooltip("Rounds in a full magazine.")]
        [SerializeField, Min(1)] private int _magazineSize = 30;

        [Tooltip("Seconds a reload takes.")]
        [SerializeField, Min(0.05f)] private float _reloadSeconds = 1.8f;

        [Tooltip("Reload by itself when the magazine runs dry (or when you tap on an empty gun).")]
        [SerializeField] private bool _autoReload = true;

        [Header("Damage")]
        [Tooltip("Damage per hit. Players will have 100 HP in two-player.")]
        [SerializeField, Min(0f)] private float _damage = 10f;

        [Tooltip("How far a shot reaches, in metres. Past this it hits nothing.")]
        [SerializeField, Min(1f)] private float _range = 40f;

        [Header("Accuracy (degrees)")]
        [Tooltip("Cone half-angle of a shot after resting. 0 = perfectly accurate.")]
        [SerializeField, Min(0f)] private float _baseSpreadDegrees = 0.4f;

        [Tooltip("Extra cone added by each shot while spraying.")]
        [SerializeField, Min(0f)] private float _bloomPerShotDegrees = 0.25f;

        [Tooltip("Most extra cone spraying can add.")]
        [SerializeField, Min(0f)] private float _maxBloomDegrees = 3f;

        [Tooltip("How fast the extra cone fades after you stop (1/s). Higher = recovers faster.")]
        [SerializeField, Min(0f)] private float _bloomRecoveryRate = 6f;

        [Header("Kick (view model)")]
        [Tooltip("How much one shot adds to the 0..1 kick value. 1 = full kick from a single shot.")]
        [SerializeField, Range(0f, 1f)] private float _recoilImpulse = 0.35f;

        [Tooltip("How fast the kick settles (1/s). Higher = snappier.")]
        [SerializeField, Min(0f)] private float _recoilRecoveryRate = 14f;

        [Tooltip("At full kick, how far the gun slides back toward the camera, in metres.")]
        [SerializeField, Min(0f)] private float _recoilKickBack = 0.03f;

        [Tooltip("At full kick, how far the muzzle tips up, in degrees.")]
        [SerializeField, Min(0f)] private float _recoilClimbDegrees = 5f;

        [Header("Recoil (moves your aim)")]
        [Tooltip("Degrees each shot pushes your aim up. You pull the phone down against it.")]
        [SerializeField, Min(0f)] private float _climbPerShotDegrees = 0.8f;

        [Tooltip("Most degrees one shot pushes your aim to a side.")]
        [SerializeField, Min(0f)] private float _driftPerShotDegrees = 0.3f;

        [Tooltip("Your aim is never pushed further than this from the middle of the screen, in degrees.")]
        [SerializeField, Min(0f)] private float _maxClimbDegrees = 6f;

        [Tooltip("How fast your aim settles back (1/s). Higher = recovers faster.")]
        [SerializeField, Min(0f)] private float _climbRecoveryRate = 4.5f;

        [Tooltip("Seconds without a shot after which the recoil pattern starts again from its first shot.")]
        [SerializeField, Min(0f)] private float _patternResetSeconds = 0.3f;

        [Tooltip("Length of the buzz you feel for each shot, in milliseconds. 0 = no buzz.")]
        [SerializeField, Range(0, 100)] private int _buzzMilliseconds = 14;

        [Tooltip("Strength of the buzz. Some phones only know on and off.")]
        [SerializeField, Range(0f, 1f)] private float _buzzStrength = 0.5f;

        [Header("Effects")]
        [Tooltip("Speed of the visible bullet streak, in m/s. Only looks; the hit itself is instant.")]
        [SerializeField, Min(1f)] private float _tracerSpeed = 120f;

        [Tooltip("Sparks emitted where a shot hits a surface.")]
        [SerializeField, Min(0)] private int _impactSparks = 10;

        [Tooltip("Size of the muzzle flash, in metres.")]
        [SerializeField, Min(0f)] private float _muzzleFlashSize = 0.06f;

        [Header("Audio (optional)")]
        [SerializeField] private AudioClip _fireClip;
        [Tooltip("The magazine drops out, or a reload on a timer starts.")]
        [SerializeField] private AudioClip _reloadClip;
        [Tooltip("The new magazine clicks in.")]
        [SerializeField] private AudioClip _magazineInClip;
        [SerializeField] private AudioClip _dryFireClip;

        public string DisplayName => _displayName;
        public string Tagline => _tagline;
        public Texture2D Picture => _picture;
        public FireMode FireMode => _fireMode;
        public float RoundsPerMinute => _roundsPerMinute;
        public int MagazineSize => _magazineSize;
        public float ReloadSeconds => _reloadSeconds;
        public bool AutoReload => _autoReload;
        public float Damage => _damage;
        public float Range => _range;
        public float BaseSpreadDegrees => _baseSpreadDegrees;
        public float BloomPerShotDegrees => _bloomPerShotDegrees;
        public float MaxBloomDegrees => _maxBloomDegrees;
        public float BloomRecoveryRate => _bloomRecoveryRate;
        public float RecoilImpulse => _recoilImpulse;
        public float RecoilRecoveryRate => _recoilRecoveryRate;
        public float RecoilKickBack => _recoilKickBack;
        public float RecoilClimbDegrees => _recoilClimbDegrees;
        public float ClimbPerShotDegrees => _climbPerShotDegrees;
        public float DriftPerShotDegrees => _driftPerShotDegrees;
        public float MaxClimbDegrees => _maxClimbDegrees;
        public float ClimbRecoveryRate => _climbRecoveryRate;
        public float PatternResetSeconds => _patternResetSeconds;
        public int BuzzMilliseconds => _buzzMilliseconds;
        public float BuzzStrength => _buzzStrength;
        public float TracerSpeed => _tracerSpeed;
        public int ImpactSparks => _impactSparks;
        public float MuzzleFlashSize => _muzzleFlashSize;
        public AudioClip FireClip => _fireClip;
        public AudioClip ReloadClip => _reloadClip;
        public AudioClip MagazineInClip => _magazineInClip;
        public AudioClip DryFireClip => _dryFireClip;
    }
}
