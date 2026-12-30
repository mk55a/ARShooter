using System;
using ARShooter.Core.Weapons;
using ARShooter.Controls;
using ARShooter.Shots;
using UnityEngine;

namespace ARShooter.Weapons
{
    /// <summary>
    /// Runs the held gun: reads the trigger, steps the Core <see cref="GunState"/>, resolves each shot from the
    /// camera toward the crosshair and raises events. Recoil pushes the crosshair off the middle of the screen. Shots are hitscan (instant along the
    /// aim line); the streak you see is only an effect. Each gun keeps its own ammo when you switch.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GunController : MonoBehaviour, IGunReadout, IGunCommands
    {
        [Tooltip("The guns this player carries (Tuning/Weapons/Loadout).")]
        [SerializeField] private WeaponLoadout _loadout;

        [Tooltip("The AR camera (XR Origin > Camera Offset > Main Camera). Shots start at its centre.")]
        [SerializeField] private Camera _aimCamera;

        [Tooltip("Component that says whether the trigger is held (TouchTriggerInput).")]
        [SerializeField] private MonoBehaviour _trigger;

        [Tooltip("Component that finds what a shot hits (ArShotResolver).")]
        [SerializeField] private MonoBehaviour _shotResolver;

        [Tooltip("Component that knows where the barrel tip is (GunViewModel on the Gun Rig).")]
        [SerializeField] private MonoBehaviour _muzzleSource;

        [Tooltip("Optional: component that reads the tilt-to-reload move (TiltReloadInput). Empty = the gun reloads by itself on a timer.")]
        [SerializeField] private MonoBehaviour _tiltReload;

        [Tooltip("Optional: component that runs aiming down the sight (GunAim). Empty = always from the hip.")]
        [SerializeField] private MonoBehaviour _aim;

        private ITriggerInput _triggerInput;
        private IGunAim _gunAim;
        private ITiltReloadInput _tilt;
        private IShotResolver _resolver;
        private IMuzzleSource _muzzle;
        private GunState[] _states;
        private readonly RecoilKick _recoil = new RecoilKick();
        private readonly AimClimb _climb = new AimClimb();
        private int _index;

        public event Action<ShotInfo> Fired;
        public event Action ReloadStarted;
        public event Action ReloadFinished;
        public event Action DryFired;
        public event Action MagazineEjected;
        public event Action MagazineInserted;
        public event Action WeaponChanged;

        public WeaponDefinition Current => _loadout.Get(_index);
        public int Rounds => _states[_index].Rounds;
        public int MagazineSize => _states[_index].MagazineSize;
        public bool IsReady { get; private set; }
        public bool MagazineOut => _states[_index].MagazineOut;
        public bool IsReloading => _states[_index].IsReloading;
        public float ReloadProgress => _states[_index].ReloadProgress;
        public float SpreadDegrees => _states[_index].CurrentSpreadDegrees * (_gunAim != null ? _gunAim.SpreadScale : 1f);
        public float Recoil => _recoil.Amount;
        public Quaternion AimTurn => _climb.Turn;
        public Vector3 AimDirection => _aimCamera.transform.rotation * _climb.Turn * Vector3.forward;

        void Awake()
        {
            _triggerInput = _trigger as ITriggerInput;
            _resolver = _shotResolver as IShotResolver;
            _muzzle = _muzzleSource as IMuzzleSource;
            _tilt = _tiltReload as ITiltReloadInput;
            _gunAim = _aim as IGunAim;

            if (_loadout == null || _loadout.Count == 0)
            {
                Fail("Loadout is empty: assign Tuning/Weapons/Loadout (with at least one weapon).");
                return;
            }

            if (_aimCamera == null) { Fail("Aim Camera is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_triggerInput == null) { Fail("Trigger needs a component that implements ITriggerInput (TouchTriggerInput)."); return; }
            if (_resolver == null) { Fail("Shot Resolver needs a component that implements IShotResolver (ArShotResolver)."); return; }
            if (_muzzle == null) { Fail("Muzzle Source needs a component that implements IMuzzleSource (GunViewModel)."); return; }

            _states = new GunState[_loadout.Count];
            for (int i = 0; i < _loadout.Count; i++)
            {
                if (_loadout.Get(i) == null)
                {
                    Fail($"Loadout slot {i} is empty: assign a WeaponDefinition.");
                    return;
                }

                _states[i] = new GunState(_loadout.Get(i)) { ManualReload = _tilt != null };
            }

            IsReady = true;
        }

        void Start()
        {
            WeaponChanged?.Invoke();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            WeaponDefinition weapon = Current;
            _recoil.Tick(weapon.RecoilRecoveryRate, dt);
            _climb.Tick(weapon.ClimbRecoveryRate, dt);

            if (_tilt != null) ReloadByTilt();

            GunTickResult result = _states[_index].Tick(dt, _triggerInput.IsHeld);
            for (int i = 0; i < result.Shots; i++)
            {
                FireOne(weapon);
            }

            if (result.DryFire) DryFired?.Invoke();
            if (result.ReloadStarted) ReloadStarted?.Invoke();
            if (result.ReloadFinished) ReloadFinished?.Invoke();
        }

        private void ReloadByTilt()
        {
            GunState state = _states[_index];
            switch (_tilt.Read(state.MagazineOut, state.CanEject && !_triggerInput.IsHeld))
            {
                case TiltReloadAction.Eject when state.TryEjectMagazine():
                    MagazineEjected?.Invoke();
                    break;
                case TiltReloadAction.Insert when state.TryInsertMagazine():
                    MagazineInserted?.Invoke();
                    break;
            }
        }

        public void RequestReload()
        {
            if (enabled && _states[_index].TryStartReload())
            {
                ReloadStarted?.Invoke();
            }
        }

        public void NextWeapon()
        {
            if (!enabled || _loadout.Count < 2)
            {
                return;
            }

            SelectWeapon((_index + 1) % _loadout.Count);
        }

        public void SelectWeapon(int index)
        {
            if (_states == null || index < 0 || index >= _states.Length)
            {
                return;
            }

            _states[_index].CancelReload();
            _index = index;
            _states[_index].ResetHandling(_triggerInput.IsHeld);
            _recoil.Reset();
            _climb.Reset();
            WeaponChanged?.Invoke();
        }

        private void FireOne(WeaponDefinition weapon)
        {
            Transform cam = _aimCamera.transform;
            Vector3 direction = ShotSpread.Apply(AimDirection, cam.up, SpreadDegrees,
                UnityEngine.Random.value, UnityEngine.Random.value);
            var ray = new Ray(cam.position, direction);

            Vector3 end;
            Vector3 normal = Vector3.zero;
            ShotHitKind kind = ShotHitKind.None;
            if (_resolver.Resolve(ray, weapon.Range, out ShotHit hit))
            {
                end = hit.Point;
                normal = hit.Normal;
                kind = hit.Kind;
                if (hit.Target != null && hit.Target.IsAlive)
                {
                    hit.Target.TakeDamage(weapon.Damage, hit.Point, direction);
                }
            }
            else
            {
                end = ray.GetPoint(weapon.Range);
            }

            _recoil.AddShot(weapon.RecoilImpulse);
            _climb.AddShot(weapon, _gunAim != null ? _gunAim.RecoilScale : 1f);
            Fired?.Invoke(new ShotInfo(weapon, _muzzle.MuzzlePosition, end, normal, kind));
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(GunController)}: {message}", this);
            enabled = false;
        }

        void OnValidate()
        {
            _trigger = InterfaceField.Resolve<ITriggerInput>(_trigger);
            _shotResolver = InterfaceField.Resolve<IShotResolver>(_shotResolver);
            _tiltReload = InterfaceField.Resolve<ITiltReloadInput>(_tiltReload);
            _aim = InterfaceField.Resolve<IGunAim>(_aim);
            _muzzleSource = InterfaceField.Resolve<IMuzzleSource>(_muzzleSource);
        }
    }
}
