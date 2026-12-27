using UnityEngine;

namespace ARShooter
{
    /// <summary>Where the held gun's barrel tip is, so effects start at the gun and not at the camera.</summary>
    public interface IMuzzleSource
    {
        Vector3 MuzzlePosition { get; }
    }

    /// <summary>The point on the held gun where the HUD attaches the ammo reading.</summary>
    public interface IReadoutAnchor
    {
        Vector3 ReadoutPosition { get; }
    }
}
