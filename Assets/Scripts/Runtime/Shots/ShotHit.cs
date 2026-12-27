using ARShooter.Core.Targets;
using UnityEngine;

namespace ARShooter.Shots
{
    public enum ShotHitKind
    {
        /// <summary>Nothing in range.</summary>
        None = 0,

        /// <summary>A real-world surface found by AR (floor, table, wall).</summary>
        Surface = 1,

        /// <summary>A game object with a collider (target, opponent hitbox).</summary>
        Target = 2,
    }

    /// <summary>What a shot hit and where.</summary>
    public readonly struct ShotHit
    {
        public ShotHit(Vector3 point, Vector3 normal, float distance, ShotHitKind kind, IDamageable target)
        {
            Point = point;
            Normal = normal;
            Distance = distance;
            Kind = kind;
            Target = target;
        }

        public Vector3 Point { get; }
        public Vector3 Normal { get; }
        public float Distance { get; }
        public ShotHitKind Kind { get; }

        /// <summary>The thing to damage, or null for surfaces and objects that cannot be hurt.</summary>
        public IDamageable Target { get; }
    }

    /// <summary>Finds the first thing along a shot. Swappable: AR surfaces now, a network-checked version later.</summary>
    public interface IShotResolver
    {
        bool Resolve(Ray ray, float range, out ShotHit hit);
    }

    /// <summary>Finds the first real-world surface along a ray: what makes the player's own room into cover.</summary>
    public interface ISurfaceProbe
    {
        bool TryFindSurface(Ray ray, float range, out Vector3 point, out Vector3 normal, out float distance);
    }
}
