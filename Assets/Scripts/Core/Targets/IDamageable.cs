using UnityEngine;

namespace ARShooter.Core.Targets
{
    /// <summary>Anything a shot can hurt: practice targets now, the opponent's hitbox in two-player.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }

        /// <param name="point">Where the shot struck.</param>
        /// <param name="direction">The way the shot was flying (length 1).</param>
        void TakeDamage(float amount, Vector3 point, Vector3 direction);
    }
}
