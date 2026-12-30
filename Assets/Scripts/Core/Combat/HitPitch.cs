using UnityEngine;

namespace ARShooter.Core.Combat
{
    /// <summary>
    /// How high the hit sound plays. It climbs as the target weakens, so you can hear how close it is to
    /// breaking without a health bar.
    /// </summary>
    public static class HitPitch
    {
        /// <param name="healthLeft">1 = untouched, 0 = broken.</param>
        /// <param name="first">Pitch of a hit on a full-health target (1 = as recorded).</param>
        /// <param name="last">Pitch just before it breaks.</param>
        public static float For(float healthLeft, float first, float last)
        {
            // Even steps: every hit raises it by the same amount. Curve healthLeft here to save the climb for the end.
            return Mathf.Lerp(last, first, healthLeft);
        }
    }
}
