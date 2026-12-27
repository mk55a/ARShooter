namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// The numbers that define how a gun behaves. Core logic reads only this interface, so it can be
    /// tested without assets; the game feeds it a <c>WeaponDefinition</c> ScriptableObject.
    /// </summary>
    public interface IWeaponSettings
    {
        FireMode FireMode { get; }

        /// <summary>Shots per minute while the trigger is held (automatic) or the fastest re-press rate (semi).</summary>
        float RoundsPerMinute { get; }

        int MagazineSize { get; }

        /// <summary>Seconds from starting a reload until the magazine is full.</summary>
        float ReloadSeconds { get; }

        /// <summary>Start a reload by itself when the last round is fired.</summary>
        bool AutoReload { get; }

        /// <summary>Cone half-angle, in degrees, of the first shot after resting.</summary>
        float BaseSpreadDegrees { get; }

        /// <summary>Degrees added to the cone by each shot (spread grows while you hold the trigger).</summary>
        float BloomPerShotDegrees { get; }

        /// <summary>Upper limit of the extra spread from bloom, in degrees.</summary>
        float MaxBloomDegrees { get; }

        /// <summary>How fast bloom fades back to zero (1/s, exponential).</summary>
        float BloomRecoveryRate { get; }
    }
}
