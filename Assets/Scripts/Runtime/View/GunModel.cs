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

        [Tooltip("Optional: the part that jumps back on every shot (the pistol's slide, the rifle's bolt).")]
        [SerializeField] private Transform _slide;

        [Tooltip("How far that part travels when fully back, in the model's own metres.")]
        [SerializeField] private Vector3 _slideTravel = new Vector3(0f, 0f, -0.026f);

        [Tooltip("Empty child in the middle of the sight, its blue arrow along the barrel. Aiming puts it in front of your eye.")]
        [SerializeField] private Transform _sight;

        [Tooltip("Optional: the glowing material of this gun. It flares with each shot.")]
        [SerializeField] private Material _glow;

        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        private Vector3 _magazineHome;
        private Vector3 _slideHome;
        private Renderer[] _renderers;
        private int[] _glowSlots;
        private MaterialPropertyBlock _block;
        private Color _glowColor;
        private float _shownGlow = 1f;

        public WeaponDefinition Weapon => _weapon;

        public Vector3 MuzzlePosition => _muzzle != null ? _muzzle.position : transform.position;

        public Vector3 ReadoutPosition => _readoutAnchor != null ? _readoutAnchor.position : transform.position;

        void Awake()
        {
            if (_magazine != null) _magazineHome = _magazine.localPosition;
            if (_slide != null) _slideHome = _slide.localPosition;
            FindGlow();
            if (_sight != null) return;
            Debug.LogWarning($"{nameof(GunModel)}: Sight is empty on {name}, so aiming lines up its middle instead. " +
                             "Add an empty child in the sight and assign it.", this);
        }

        /// <summary>
        /// The pose of this model's rig that puts the sight straight in front of the eye. Worked out from the Sight
        /// marker, so a new gun needs no numbers typed in.
        /// </summary>
        public Pose AimPose(float eyeDistance)
        {
            Transform rig = transform.parent;
            Transform sight = _sight != null ? _sight : transform;
            Quaternion turn = Quaternion.Inverse(Quaternion.Inverse(rig.rotation) * sight.rotation);
            Vector3 place = rig.InverseTransformPoint(sight.position);
            return new Pose(Vector3.forward * eyeDistance - turn * place, turn);
        }

        /// <summary>0 = closed, 1 = fully back.</summary>
        public void ShowSlide(float back)
        {
            if (_slide != null) _slide.localPosition = _slideHome + _slideTravel * back;
        }

        /// <summary>1 = the material's own glow, 2 = twice as bright.</summary>
        public void ShowGlow(float strength)
        {
            if (_glow == null || Mathf.Abs(strength - _shownGlow) < 0.01f) return;
            _shownGlow = strength;
            _block.SetColor(EmissionColor, _glowColor * strength);
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_glowSlots[i] >= 0) _renderers[i].SetPropertyBlock(_block, _glowSlots[i]);
            }
        }

        private void FindGlow()
        {
            if (_glow == null) return;
            _block = new MaterialPropertyBlock();
            _glowColor = _glow.GetColor(EmissionColor);
            _renderers = GetComponentsInChildren<Renderer>(true);
            _glowSlots = new int[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _glowSlots[i] = System.Array.IndexOf(_renderers[i].sharedMaterials, _glow);
            }
        }

        /// <summary>0 = magazine in place, 1 = fully out.</summary>
        public void ShowMagazine(float outAmount)
        {
            if (_magazine != null) _magazine.localPosition = _magazineHome + _magazineDrop * outAmount;
        }
    }
}
