using System;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// A 0..1 "how hard the gun just kicked" value for the view model. Each shot adds an impulse; it decays
    /// exponentially (frame-rate independent). The view model turns it into a push back and a muzzle climb.
    /// </summary>
    public sealed class RecoilKick
    {
        public float Amount { get; private set; }

        public void AddShot(float impulse)
        {
            Amount = Math.Min(Amount + impulse, 1f);
        }

        public void Tick(float recoveryRate, float deltaTime)
        {
            Amount *= (float)Math.Exp(-recoveryRate * deltaTime);
        }

        public void Reset() => Amount = 0f;
    }
}
