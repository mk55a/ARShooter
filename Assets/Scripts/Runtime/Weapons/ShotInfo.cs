using ARShooter.Shots;
using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>One fired round, as effects need it: where it left the barrel and where it ended.</summary>
    public readonly struct ShotInfo
    {
        public ShotInfo(WeaponDefinition weapon, Vector3 muzzle, Vector3 end, Vector3 normal, ShotHitKind kind)
        {
            Weapon = weapon;
            Muzzle = muzzle;
            End = end;
            Normal = normal;
            Kind = kind;
        }

        public WeaponDefinition Weapon { get; }
        public Vector3 Muzzle { get; }

        /// <summary>The hit point, or the end of the gun's range on a miss.</summary>
        public Vector3 End { get; }

        /// <summary>Surface normal at the hit (zero on a miss).</summary>
        public Vector3 Normal { get; }

        public ShotHitKind Kind { get; }
    }
}
