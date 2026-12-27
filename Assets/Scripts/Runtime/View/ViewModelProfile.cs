using UnityEngine;

namespace ARShooter.View
{
    /// <summary>How the held gun sits on screen and moves: rest pose, sway, reload and switch animation.</summary>
    [CreateAssetMenu(menuName = "ARShooter/View Model Profile", fileName = "ViewModelProfile")]
    public sealed class ViewModelProfile : ScriptableObject
    {
        [Header("Rest pose (relative to the camera, metres)")]
        [Tooltip("Where the gun rests. x = right, y = up, z = forward. Centre-bottom of the screen by default.")]
        [SerializeField] private Vector3 _restPosition = new Vector3(0f, -0.09f, 0.26f);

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
