using UnityEngine;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// Whether the sight is up. The player switches it on and off; walking or reloading lowers it, because you
    /// cannot look through a sight while doing either.
    /// </summary>
    public sealed class AimStance
    {
        /// <summary>The player has aiming switched on, even if the sight is down for the moment.</summary>
        public bool Wanted { get; private set; }

        /// <summary>0 = at the hip, 1 = looking through the sight. Moves at a steady speed.</summary>
        public float Amount { get; private set; }

        public void Toggle() => Wanted = !Wanted;

        /// <param name="moving">The player is walking or stepping.</param>
        /// <param name="handsBusy">Reloading, or the magazine is out.</param>
        /// <param name="comesBackUp">True: the sight rises again when the player stands still. False: walking switches it off.</param>
        /// <param name="seconds">Time from hip to sight.</param>
        public void Tick(float deltaTime, bool moving, bool handsBusy, bool comesBackUp, float seconds)
        {
            if (moving && !comesBackUp) Wanted = false;
            float goal = Wanted && !moving && !handsBusy ? 1f : 0f;
            Amount = Mathf.MoveTowards(Amount, goal, deltaTime / Mathf.Max(seconds, 0.0001f));
        }

        public void Reset()
        {
            Wanted = false;
            Amount = 0f;
        }
    }
}
