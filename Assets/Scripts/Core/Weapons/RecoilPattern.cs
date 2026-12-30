using UnityEngine;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// Which way each shot of a burst pushes the aim. It depends only on the shot's number, never on chance, so a
    /// player can learn the pattern and pull against it.
    /// </summary>
    public static class RecoilPattern
    {
        /// <param name="shot">0 = first shot after a pause, 1 = the next one, and so on.</param>
        /// <param name="climb">Degrees this gun climbs per shot.</param>
        /// <param name="drift">Most degrees this gun drifts to a side per shot.</param>
        /// <returns>Degrees to push the aim: x = right (negative = left), y = up.</returns>
        public static Vector2 Push(int shot, float climb, float drift)
        {
            // TODO(human): shape the burst. This version climbs evenly and weaves slowly from side to side.
            return new Vector2(drift * Mathf.Sin(shot * 0.7f), climb);
        }
    }
}
