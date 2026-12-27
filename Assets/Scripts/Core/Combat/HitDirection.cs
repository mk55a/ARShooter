using UnityEngine;

namespace ARShooter.Core.Combat
{
    /// <summary>Where a hit came from, as an angle for the HUD: 0 = in front, 90 = right, 180 = behind, -90 = left.</summary>
    public static class HitDirection
    {
        public static float Bearing(Vector3 playerForward, Vector3 playerPosition, Vector3 source)
        {
            playerForward.y = 0f;
            Vector3 toSource = source - playerPosition;
            toSource.y = 0f;
            if (playerForward.sqrMagnitude < 0.000001f || toSource.sqrMagnitude < 0.000001f) return 0f;
            return Vector3.SignedAngle(playerForward, toSource, Vector3.up);
        }
    }
}
