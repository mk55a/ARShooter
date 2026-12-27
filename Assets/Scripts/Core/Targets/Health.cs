using System;

namespace ARShooter.Core.Targets
{
    /// <summary>Hit points with a floor at zero. Shared by targets now and by players in two-player.</summary>
    public sealed class Health
    {
        public Health(float max)
        {
            if (max <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(max));
            }

            Max = max;
            Current = max;
        }

        public float Max { get; }

        public float Current { get; private set; }

        public bool IsAlive => Current > 0f;

        public float Fraction => Current / Max;

        /// <summary>Applies damage. Returns true only on the hit that takes it to zero.</summary>
        public bool Damage(float amount)
        {
            if (amount < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (!IsAlive)
            {
                return false;
            }

            Current = Math.Max(Current - amount, 0f);
            return !IsAlive;
        }

        public void Restore() => Current = Max;
    }
}
