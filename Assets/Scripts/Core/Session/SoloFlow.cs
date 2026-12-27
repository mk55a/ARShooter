namespace ARShooter.Core.Session
{
    public enum SoloStep
    {
        Scan = 0,
        Moves = 1,
        Guns = 2,
        Fight = 3,
    }

    /// <summary>
    /// The order of the solo screens: scan the room, see how to move (first time only), choose a gun, fight.
    /// From a fight the player can go back to the guns, never back to scanning.
    /// </summary>
    public sealed class SoloFlow
    {
        private bool _movesSeen;

        public SoloFlow(bool movesSeen) => _movesSeen = movesSeen;

        public SoloStep Step { get; private set; } = SoloStep.Scan;

        public bool MovesSeen => _movesSeen;

        public SoloStep Next()
        {
            switch (Step)
            {
                case SoloStep.Scan:
                    Step = _movesSeen ? SoloStep.Guns : SoloStep.Moves;
                    break;
                case SoloStep.Moves:
                    _movesSeen = true;
                    Step = SoloStep.Guns;
                    break;
                case SoloStep.Guns:
                    Step = SoloStep.Fight;
                    break;
            }

            return Step;
        }

        public bool TryReturnToGuns()
        {
            if (Step != SoloStep.Fight) return false;
            Step = SoloStep.Guns;
            return true;
        }
    }
}
