using UnityEngine;

namespace ARShooter.Core.Combat
{
    /// <summary>
    /// Geometry of the slow shots fired at the player. The bolt moves far in one frame, so the test covers the
    /// whole step (swept), never only its end point.
    /// </summary>
    public static class BoltMath
    {
        /// <summary>True if the segment from..to passes within radius of the centre.</summary>
        public static bool SegmentHitsSphere(Vector3 from, Vector3 to, Vector3 center, float radius)
        {
            Vector3 step = to - from;
            float lengthSquared = step.sqrMagnitude;
            float t = lengthSquared > 0f ? Mathf.Clamp01(Vector3.Dot(center - from, step) / lengthSquared) : 0f;
            return (from + step * t - center).sqrMagnitude <= radius * radius;
        }

        /// <summary>
        /// Whether a real surface stops the bolt. The phone only sees the room from where the player stands, so
        /// the test runs along the line from the eye to the bolt: a surface nearer than the bolt is between them.
        /// It counts as reached once the bolt is within reach of it; until then the bolt flies on behind it.
        /// </summary>
        public static bool IsStoppedByCover(float surfaceDistance, float boltDistance, float reach) =>
            surfaceDistance < boltDistance && boltDistance - surfaceDistance <= reach;
    }
}
