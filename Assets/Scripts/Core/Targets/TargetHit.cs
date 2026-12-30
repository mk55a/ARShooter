using System;
using UnityEngine;

namespace ARShooter.Core.Targets
{
    /// <summary>One shot that hurt a target: all that the sound, the hit marker and the sparks need to react.</summary>
    public readonly struct TargetHit
    {
        public TargetHit(Vector3 point, Vector3 direction, float healthLeft)
        {
            Point = point;
            Direction = direction;
            HealthLeft = healthLeft;
        }

        /// <summary>Where the shot struck.</summary>
        public Vector3 Point { get; }

        /// <summary>The way the shot was flying (length 1).</summary>
        public Vector3 Direction { get; }

        /// <summary>1 = untouched, 0 = this hit broke it.</summary>
        public float HealthLeft { get; }

        public bool Broke => HealthLeft <= 0f;
    }

    /// <summary>
    /// Tells when shots land. Everything that confirms a hit listens to this, so the opponent in two-player gets
    /// the same feedback as the practice target.
    /// </summary>
    public interface IHitSource
    {
        event Action<TargetHit> Struck;
    }
}
