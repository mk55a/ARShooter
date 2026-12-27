namespace ARShooter.Core.Weapons
{
    /// <summary>How a gun reacts to the trigger being held.</summary>
    public enum FireMode
    {
        /// <summary>Holding keeps firing until the magazine is empty or the trigger is released.</summary>
        Automatic = 0,

        /// <summary>One shot per press; holding does not fire again.</summary>
        SemiAutomatic = 1,
    }
}
