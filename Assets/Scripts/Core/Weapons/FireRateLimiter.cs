using System;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// Turns "the trigger is held" into an exact number of shots per frame. A cooldown carries its
    /// leftover time across frames, so 600 rounds a minute stays 600 whether the game runs at 30 or
    /// 120 FPS, and a very fast gun can fire more than once in a long frame.
    /// </summary>
    public sealed class FireRateLimiter
    {
        private float _cooldown;

        /// <summary>Seconds until the next shot is allowed (0 when ready).</summary>
        public float Cooldown => _cooldown;

        public bool IsReady => _cooldown <= 0f;

        /// <summary>Counts the cooldown down. While idle it stops at zero instead of banking shots.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            _cooldown -= deltaTime;
        }

        /// <summary>
        /// Takes one shot if the cooldown allows it. While the trigger stays held the leftover time is kept
        /// (cooldown may sit below zero for a moment), which is what keeps the rate exact.
        /// </summary>
        public bool TryConsume(float interval)
        {
            if (_cooldown > 0f)
            {
                return false;
            }

            _cooldown += interval;
            return true;
        }

        /// <summary>Call when the trigger is released so time spent idle is not saved up as instant shots.</summary>
        public void ClampIdle()
        {
            if (_cooldown < 0f)
            {
                _cooldown = 0f;
            }
        }

        public void Reset() => _cooldown = 0f;
    }
}
