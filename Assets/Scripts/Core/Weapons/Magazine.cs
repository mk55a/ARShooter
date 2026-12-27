using System;

namespace ARShooter.Core.Weapons
{
    /// <summary>Rounds in the magazine. A reload refills it completely.</summary>
    public sealed class Magazine
    {
        public Magazine(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "A magazine holds at least one round.");
            }

            Capacity = capacity;
            Rounds = capacity;
        }

        public int Capacity { get; }

        public int Rounds { get; private set; }

        public bool IsEmpty => Rounds == 0;

        public bool IsFull => Rounds == Capacity;

        public bool TryTakeRound()
        {
            if (Rounds == 0)
            {
                return false;
            }

            Rounds--;
            return true;
        }

        public void Refill() => Rounds = Capacity;
    }
}
