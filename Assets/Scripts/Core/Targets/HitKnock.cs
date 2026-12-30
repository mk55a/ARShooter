using UnityEngine;

namespace ARShooter.Core.Targets
{
    /// <summary>
    /// How far hits have pushed a target off its spot. Each hit adds a push, it springs back by itself, and it
    /// has a limit, so holding the trigger shakes the target but never shoves it through a wall.
    /// </summary>
    public sealed class HitKnock
    {
        /// <summary>The push now, in metres.</summary>
        public Vector3 Offset { get; private set; }

        public void Add(Vector3 direction, float distance, float limit) =>
            Offset = Vector3.ClampMagnitude(Offset + direction * distance, limit);

        /// <param name="returnRate">How fast it comes back, in 1/s.</param>
        public void Tick(float returnRate, float deltaTime) => Offset *= Mathf.Exp(-returnRate * deltaTime);

        public void Reset() => Offset = Vector3.zero;
    }
}
