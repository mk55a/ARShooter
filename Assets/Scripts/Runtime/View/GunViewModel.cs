using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.View
{
    /// <summary>
    /// Shows the held gun in front of the camera and moves it: kick and muzzle climb on each shot, a lag
    /// ("sway") when you turn the phone, a dip and tilt while reloading, and a raise when you switch guns. All
    /// gun models are children made in the Editor; switching just turns the right one on.
    /// Sits on the "Gun Rig", a child of the AR camera.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GunViewModel : MonoBehaviour, IMuzzleSource, IReadoutAnchor
    {
        [Tooltip("Rest pose, sway and reload animation (Tuning/ViewModelProfile).")]
        [SerializeField] private ViewModelProfile _profile;

        [Tooltip("The gun to show (GunController).")]
        [SerializeField] private MonoBehaviour _gun;

        [Tooltip("Every gun model under this rig, one per weapon in the loadout.")]
        [SerializeField] private GunModel[] _models = new GunModel[0];

        private IGunReadout _readout;
        private GunModel _active;
        private Quaternion _lastCameraRotation;
        private Vector3 _sway;
        private float _raiseTimer;
        private float _out;

        public Vector3 MuzzlePosition => AtRealDistance(_active != null ? _active.MuzzlePosition : transform.position);

        public Vector3 ReadoutPosition => _active != null ? _active.ReadoutPosition : transform.position;

        void Awake()
        {
            _readout = _gun as IGunReadout;
            if (_profile == null) { Fail("Profile is empty: assign Tuning/ViewModelProfile."); return; }
            if (_readout == null) { Fail("Gun needs a component that implements IGunReadout (GunController)."); return; }
            if (transform.parent == null) { Fail("Gun Rig must be a child of the AR camera."); return; }
            _lastCameraRotation = transform.parent.rotation;
        }

        void OnEnable()
        {
            if (_readout == null) return;
            _readout.WeaponChanged += OnWeaponChanged;
            // The gun may have been chosen while this was hidden, so catch up.
            _lastCameraRotation = transform.parent.rotation;
            OnWeaponChanged();
        }

        void OnDisable()
        {
            if (_readout != null) _readout.WeaponChanged -= OnWeaponChanged;
        }

        /// <summary>
        /// The rig is drawn small and very near the lens (its parent is scaled down), so real furniture never cuts
        /// through the gun. This gives the same spot on screen at the distance the gun appears to have, which is
        /// where flashes and streaks have to start.
        /// </summary>
        private Vector3 AtRealDistance(Vector3 position)
        {
            Transform view = transform.parent;
            return view == null ? position : view.position + (position - view.position) / view.lossyScale.x;
        }

        private void OnWeaponChanged()
        {
            _active = null;
            for (int i = 0; i < _models.Length; i++)
            {
                bool match = _models[i] != null && _models[i].Weapon == _readout.Current;
                _models[i].gameObject.SetActive(match);
                if (match) _active = _models[i];
            }

            if (_active == null)
            {
                Debug.LogError($"{nameof(GunViewModel)}: no Gun Model for weapon '{_readout.Current.name}'. Add one " +
                               "under the Gun Rig and list it in Models.", this);
            }

            _raiseTimer = _profile.RaiseSeconds;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            WeaponDefinition weapon = _readout.Current;

            // Sway: turning the camera leaves the gun slightly behind, then it catches up.
            Quaternion cameraRotation = transform.parent.rotation;
            Quaternion turn = Quaternion.Inverse(_lastCameraRotation) * cameraRotation;
            _lastCameraRotation = cameraRotation;
            turn.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;
            if (float.IsFinite(axis.x) && Mathf.Abs(angle) > 0.0001f)
            {
                Vector3 lag = new Vector3(-axis.y, axis.x, 0f) * (angle * Mathf.Deg2Rad * _profile.SwayAmount);
                _sway = Vector3.ClampMagnitude(_sway + lag, _profile.MaxSway);
            }

            _sway *= Mathf.Exp(-_profile.SwayFollowRate * dt);

            // Reload: drop and tilt, shaped as a hump so the gun comes back up as the reload finishes.
            float reloadHump = Mathf.Sin(_readout.ReloadProgress * Mathf.PI);

            // Switching: the new gun rises from below with an ease-out.
            _raiseTimer = Mathf.Max(_raiseTimer - dt, 0f);
            float lowered = _raiseTimer / _profile.RaiseSeconds;
            lowered *= lowered;

            // Tilt reload: turn the gun on its side and let the magazine hang below, until the phone comes up again.
            _out = Mathf.Lerp(_readout.MagazineOut ? 1f : 0f, _out, Mathf.Exp(-_profile.MagazineOutRate * dt));
            if (_active != null) _active.ShowMagazine(_out);

            float kick = _readout.Recoil;
            Vector3 position = _profile.RestPosition + _sway + _profile.MagazineOutOffset * _out
                + Vector3.back * (weapon.RecoilKickBack * kick)
                + Vector3.down * (_profile.ReloadDrop * reloadHump + _profile.RaiseDrop * lowered);
            Quaternion rotation = Quaternion.Euler(
                -weapon.RecoilClimbDegrees * kick + _profile.ReloadTiltDegrees * 0.4f * reloadHump,
                0f,
                _profile.ReloadTiltDegrees * reloadHump)
                * Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(_profile.MagazineOutTurn), _out);

            transform.SetLocalPositionAndRotation(position, rotation);
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(GunViewModel)}: {message}", this);
            enabled = false;
        }

        void OnValidate() => _gun = InterfaceField.Resolve<IGunReadout>(_gun);
    }
}
