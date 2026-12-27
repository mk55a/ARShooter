namespace ARShooter.Core.Targets
{
    /// <summary>Anything a shot can hurt: practice targets now, the opponent's hitbox in two-player.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }

        void TakeDamage(float amount);
    }
}
