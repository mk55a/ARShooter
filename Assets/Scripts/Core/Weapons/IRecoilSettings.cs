namespace ARShooter.Core.Weapons
{
    /// <summary>How far one gun's shots push your aim. Separate from the kick you only see on the gun model.</summary>
    public interface IRecoilSettings
    {
        /// <summary>Degrees each shot pushes the aim up.</summary>
        float ClimbPerShotDegrees { get; }

        /// <summary>Most degrees one shot pushes the aim to a side.</summary>
        float DriftPerShotDegrees { get; }

        /// <summary>The aim is never pushed further from the middle of the screen than this, in degrees.</summary>
        float MaxClimbDegrees { get; }

        /// <summary>How fast the aim settles back to the middle (1/s, exponential).</summary>
        float ClimbRecoveryRate { get; }

        /// <summary>Seconds without a shot after which the recoil pattern starts again.</summary>
        float PatternResetSeconds { get; }
    }
}
