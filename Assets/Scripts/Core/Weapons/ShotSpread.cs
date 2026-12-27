using UnityEngine;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// Bends an aim direction to a random point inside a cone. The two random numbers are passed in, so the
    /// maths is deterministic and testable. Points are spread evenly over the cone's disc (square root on the
    /// radius), not bunched in the middle.
    /// </summary>
    public static class ShotSpread
    {
        /// <param name="forward">Aim direction (normalised).</param>
        /// <param name="up">Any direction not parallel to <paramref name="forward"/>; the camera's up.</param>
        /// <param name="halfAngleDegrees">Cone half-angle.</param>
        /// <param name="u">Random 0..1, picks the distance from the centre.</param>
        /// <param name="v">Random 0..1, picks the angle around the centre.</param>
        public static Vector3 Apply(Vector3 forward, Vector3 up, float halfAngleDegrees, float u, float v)
        {
            if (halfAngleDegrees <= 0f)
            {
                return forward;
            }

            Vector3 right = Vector3.Cross(up, forward).normalized;
            Vector3 trueUp = Vector3.Cross(forward, right);
            float radius = Mathf.Tan(halfAngleDegrees * Mathf.Deg2Rad) * Mathf.Sqrt(Mathf.Clamp01(u));
            float theta = 2f * Mathf.PI * v;
            Vector3 offset = (right * Mathf.Cos(theta) + trueUp * Mathf.Sin(theta)) * radius;
            return (forward + offset).normalized;
        }
    }
}
