using ARShooter.Core.Weapons;
using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>Aiming down the sight: how fast, how much it helps, and what counts as walking.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Aim Tuning", fileName = "AimTuning")]
    public sealed class AimTuning : ScriptableObject, IStepSettings
    {
        [Header("Aiming")]
        [Tooltip("Seconds the gun takes to come up to your eye, and to go back down.")]
        [SerializeField, Min(0.01f)] private float _raiseSeconds = 0.18f;

        [Tooltip("How much of the gun's inaccuracy is left while aiming. 0.25 = shots land four times closer together.")]
        [SerializeField, Range(0f, 1f)] private float _spreadWhileAiming = 0.25f;

        [Tooltip("How much of the recoil is left while aiming. 1 = the same as from the hip.")]
        [SerializeField, Range(0f, 1f)] private float _recoilWhileAiming = 0.6f;

        [Header("Walking lowers the sight")]
        [Tooltip("On: the sight comes back up by itself when you stand still. Off: walking switches aiming off, and you tap again.")]
        [SerializeField] private bool _comesBackUp = true;

        [Tooltip("Speed that counts as walking, in m/s. A calm step is about 0.6 to 1. Higher = you can creep while aiming.")]
        [SerializeField, Min(0.05f)] private float _startSpeed = 0.5f;

        [Tooltip("Below this speed you stand still again, in m/s. Keep it under Start Speed.")]
        [SerializeField, Min(0.01f)] private float _stopSpeed = 0.25f;

        [Tooltip("How quickly walking is noticed (1/s). Higher = sooner, but shaky hands count sooner too.")]
        [SerializeField, Min(0.1f)] private float _followRate = 12f;

        [Tooltip("How far from your body you hold the phone, in metres. Used to tell turning on the spot from walking.")]
        [SerializeField, Min(0f)] private float _armLength = 0.4f;

        public float RaiseSeconds => _raiseSeconds;
        public float SpreadWhileAiming => _spreadWhileAiming;
        public float RecoilWhileAiming => _recoilWhileAiming;
        public bool ComesBackUp => _comesBackUp;
        public float StartSpeed => _startSpeed;
        public float StopSpeed => _stopSpeed;
        public float FollowRate => _followRate;
        public float ArmLength => _armLength;

        void OnValidate() => _stopSpeed = Mathf.Min(_stopSpeed, _startSpeed);
    }
}
