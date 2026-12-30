using UnityEngine;

namespace ARShooter.Core.Weapons
{
    /// <summary>The limits <see cref="StepDetector"/> uses.</summary>
    public interface IStepSettings
    {
        /// <summary>Speed that counts as walking, in m/s.</summary>
        float StartSpeed { get; }

        /// <summary>Speed below which the player stands still again, in m/s. Lower than the start speed, so it does not flicker.</summary>
        float StopSpeed { get; }

        /// <summary>How quickly the measured speed follows the real one (1/s).</summary>
        float FollowRate { get; }

        /// <summary>How far in front of the body the phone is held, in metres.</summary>
        float ArmLength { get; }
    }

    /// <summary>
    /// Tells walking from turning, using only the phone. Turning on the spot swings the phone sideways at walking
    /// speed, but the body behind it stays put; tipping the wrist moves the guessed body but not the phone. So the
    /// player only counts as walking when both move. Up and down is ignored: ducking keeps the sight up.
    /// </summary>
    public sealed class StepDetector
    {
        private const float FastestPerson = 4f;   // tracking can jump; a person cannot
        private const float LevelEnough = 0.2f;   // looking nearly straight down gives no usable heading

        private Vector3 _phone;
        private Vector3 _body;
        private Vector3 _heading = Vector3.forward;
        private float _speed;
        private bool _started;

        public bool IsMoving { get; private set; }

        public void Tick(Vector3 phone, Vector3 forward, float deltaTime, IStepSettings settings)
        {
            var flat = new Vector3(forward.x, 0f, forward.z);
            if (flat.magnitude > LevelEnough) _heading = flat.normalized;
            phone.y = 0f;
            Vector3 body = phone - _heading * settings.ArmLength;

            if (_started && deltaTime > 0f)
            {
                float moved = Mathf.Min((phone - _phone).magnitude, (body - _body).magnitude);
                float speed = Mathf.Min(moved / deltaTime, FastestPerson);
                _speed = Mathf.Lerp(speed, _speed, Mathf.Exp(-settings.FollowRate * deltaTime));
                IsMoving = _speed > (IsMoving ? settings.StopSpeed : settings.StartSpeed);
            }

            _started = true;
            _phone = phone;
            _body = body;
        }

        public void Reset()
        {
            _started = false;
            _speed = 0f;
            IsMoving = false;
        }
    }
}
