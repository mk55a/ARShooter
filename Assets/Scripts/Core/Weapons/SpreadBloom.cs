using System;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// The accuracy cone. Each shot widens it a little ("bloom") up to a cap, and it shrinks back with a
    /// frame-rate independent exponential decay. Tapping stays accurate; spraying gets loose.
    /// </summary>
    public sealed class SpreadBloom
    {
        private readonly IWeaponSettings _settings;

        public SpreadBloom(IWeaponSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>Extra degrees from recent shots.</summary>
        public float Bloom { get; private set; }

        /// <summary>The cone half-angle, in degrees, to use for the next shot.</summary>
        public float CurrentSpreadDegrees => _settings.BaseSpreadDegrees + Bloom;

        public void AddShot()
        {
            Bloom = Math.Min(Bloom + _settings.BloomPerShotDegrees, _settings.MaxBloomDegrees);
        }

        public void Tick(float deltaTime)
        {
            Bloom *= (float)Math.Exp(-_settings.BloomRecoveryRate * deltaTime);
        }

        public void Reset() => Bloom = 0f;
    }
}
