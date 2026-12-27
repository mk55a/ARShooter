using ARShooter.Core.Weapons;

namespace ARShooter.Tests
{
    /// <summary>Plain settings stub so Core tests need no assets.</summary>
    internal sealed class TestWeaponSettings : IWeaponSettings
    {
        public FireMode FireMode { get; set; } = FireMode.Automatic;
        public float RoundsPerMinute { get; set; } = 600f;
        public int MagazineSize { get; set; } = 10;
        public float ReloadSeconds { get; set; } = 1f;
        public bool AutoReload { get; set; } = true;
        public float BaseSpreadDegrees { get; set; } = 0.5f;
        public float BloomPerShotDegrees { get; set; } = 0.25f;
        public float MaxBloomDegrees { get; set; } = 2f;
        public float BloomRecoveryRate { get; set; } = 5f;
    }
}
