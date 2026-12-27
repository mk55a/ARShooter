using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>The guns a player can carry, in switching order. The future selection screen will write this.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Weapon Loadout", fileName = "Loadout")]
    public sealed class WeaponLoadout : ScriptableObject
    {
        [Tooltip("Guns in switching order. The first one is held at start.")]
        [SerializeField] private WeaponDefinition[] _weapons = new WeaponDefinition[0];

        public int Count => _weapons.Length;

        public WeaponDefinition Get(int index) => _weapons[index];
    }
}
