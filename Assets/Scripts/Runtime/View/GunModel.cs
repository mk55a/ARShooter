using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.View
{
    /// <summary>Marks a gun view model prefab: which weapon it shows and where its barrel tip is.</summary>
    [DisallowMultipleComponent]
    public sealed class GunModel : MonoBehaviour
    {
        [Tooltip("The weapon this model represents.")]
        [SerializeField] private WeaponDefinition _weapon;

        [Tooltip("Empty child at the barrel tip. Flash and bullet streaks start here.")]
        [SerializeField] private Transform _muzzle;

        [Tooltip("Optional: the magazine part. It drops during a tilt reload.")]
        [SerializeField] private Transform _magazine;

        [Tooltip("Optional: empty child on the gun's left where the ammo reading is attached.")]
        [SerializeField] private Transform _readoutAnchor;

        [Tooltip("How far the magazine sits from its place while it is out, in the model's own metres.")]
        [SerializeField] private Vector3 _magazineDrop = new Vector3(0f, -0.075f, 0.004f);

        private Vector3 _magazineHome;

        public WeaponDefinition Weapon => _weapon;

        public Vector3 MuzzlePosition => _muzzle != null ? _muzzle.position : transform.position;

        public Vector3 ReadoutPosition => _readoutAnchor != null ? _readoutAnchor.position : transform.position;

        void Awake()
        {
            if (_magazine != null) _magazineHome = _magazine.localPosition;
        }

        /// <summary>0 = magazine in place, 1 = fully out.</summary>
        public void ShowMagazine(float outAmount)
        {
            if (_magazine != null) _magazine.localPosition = _magazineHome + _magazineDrop * outAmount;
        }
    }
}
