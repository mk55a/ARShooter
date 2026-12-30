using UnityEngine;

namespace ARShooter.View
{
    /// <summary>How the held gun sits on screen and moves: rest pose, sway, reload and switch animation.</summary>
    [CreateAssetMenu(menuName = "ARShooter/View Model Profile", fileName = "ViewModelProfile")]
    public sealed class ViewModelProfile : ScriptableObject
    {
        [Header("Rest pose (relative to the camera, metres)")]
        [Tooltip("Where the gun rests. x = right, y = up, z = forward. Low and a little right by default, so it does not hide the target.")]
        [SerializeField] private Vector3 _restPosition = new Vector3(0.05f, -0.135f, 0.27f);

        [Header("Sway")]
        [Tooltip("How far the gun lags behind when you turn the phone, in metres per radian of turn.")]
        [SerializeField, Min(0f)] private float _swayAmount = 0.03f;

        [Tooltip("Most the gun can lag, in metres.")]
        [SerializeField, Min(0f)] private float _maxSway = 0.02f;

        [Tooltip("How quickly the gun catches up with the camera (1/s). Higher = stiffer.")]
        [SerializeField, Min(0f)] private float _swayFollowRate = 10f;

        [Header("Reload")]
        [Tooltip("How far the gun drops during a reload, in metres.")]
        [SerializeField, Min(0f)] private float _reloadDrop = 0.06f;

        [Tooltip("How far the gun tilts during a reload, in degrees.")]
        [SerializeField] private float _reloadTiltDegrees = 25f;

        [Header("Tilt reload (magazine out)")]
        [Tooltip("Where the gun moves while the magazine is out, from the rest pose, in metres.")]
        [SerializeField] private Vector3 _magazineOutOffset = new Vector3(0.03f, 0.045f, 0.12f);

        [Tooltip("How the gun turns while the magazine is out, in degrees, so you see its side and the magazine.")]
        [SerializeField] private Vector3 _magazineOutTurn = new Vector3(-10f, -36f, 26f);

        [Tooltip("How quickly the gun moves into and out of that pose (1/s). Higher = snappier.")]
        [SerializeField, Min(0.1f)] private float _magazineOutRate = 11f;

        [Header("Switching")]
        [Tooltip("Seconds the new gun takes to come up after switching.")]
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.25f;

        [Tooltip("How far below the rest pose a new gun starts, in metres.")]
        [SerializeField, Min(0f)] private float _raiseDrop = 0.12f;

        [Header("Aiming down the sight")]
        [Tooltip("Distance from your eye to the sight while aiming, in metres. Smaller = the sight looks bigger.")]
        [SerializeField, Min(0.05f)] private float _sightDistance = 0.22f;

        [Tooltip("How much of the kick you still see while aiming. Too much hides the target behind the gun.")]
        [SerializeField, Range(0f, 1f)] private float _kickWhileAiming = 0.45f;

        [Tooltip("How much of the lag behind the phone is left while aiming.")]
        [SerializeField, Range(0f, 1f)] private float _swayWhileAiming = 0.15f;

        [Header("Shot")]
        [Tooltip("Seconds the slide takes to close again after a shot.")]
        [SerializeField, Min(0.01f)] private float _slideSeconds = 0.09f;

        [Tooltip("How far the gun rolls to a side with the kick, in degrees. The side changes with every shot.")]
        [SerializeField, Min(0f)] private float _kickRollDegrees = 3.5f;

        [Tooltip("How much brighter the gun's lights get with a full kick. 2 = three times as bright as at rest.")]
        [SerializeField, Min(0f)] private float _glowFlare = 2f;

        public float SightDistance => _sightDistance;
        public float KickWhileAiming => _kickWhileAiming;
        public float SwayWhileAiming => _swayWhileAiming;
        public float SlideSeconds => _slideSeconds;
        public float KickRollDegrees => _kickRollDegrees;
        public float GlowFlare => _glowFlare;
        public Vector3 RestPosition => _restPosition;
        public float SwayAmount => _swayAmount;
        public float MaxSway => _maxSway;
        public float SwayFollowRate => _swayFollowRate;
        public float ReloadDrop => _reloadDrop;
        public float ReloadTiltDegrees => _reloadTiltDegrees;
        public Vector3 MagazineOutOffset => _magazineOutOffset;
        public Vector3 MagazineOutTurn => _magazineOutTurn;
        public float MagazineOutRate => _magazineOutRate;
        public float RaiseSeconds => _raiseSeconds;
        public float RaiseDrop => _raiseDrop;
    }
}
