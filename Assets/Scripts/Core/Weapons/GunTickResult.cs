namespace ARShooter.Core.Weapons
{
    /// <summary>What happened to a gun during one <see cref="GunState.Tick"/>; the runtime turns it into effects and events.</summary>
    public readonly struct GunTickResult
    {
        public GunTickResult(int shots, bool reloadStarted, bool reloadFinished, bool dryFire)
        {
            Shots = shots;
            ReloadStarted = reloadStarted;
            ReloadFinished = reloadFinished;
            DryFire = dryFire;
        }

        /// <summary>Rounds fired this tick (usually 0 or 1; a fast gun in a long frame can fire more).</summary>
        public int Shots { get; }

        public bool ReloadStarted { get; }

        public bool ReloadFinished { get; }

        /// <summary>The trigger was pressed on an empty magazine ("click").</summary>
        public bool DryFire { get; }
    }
}
