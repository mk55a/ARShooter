using System;
using ARShooter.Core.Scanning;
using ARShooter.Core.Session;
using ARShooter.Player;
using ARShooter.Scanning;
using ARShooter.Targets;
using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.Session
{
    /// <summary>Which solo screen is up, and the ways to move between them.</summary>
    public interface ISoloSession
    {
        SoloStep Step { get; }

        /// <summary>The phone knows the room well enough to play.</summary>
        bool RoomReady { get; }

        event Action<SoloStep> StepChanged;

        void Next();
        void ChooseGun(int loadoutIndex);
        void ReturnToGuns();
    }

    /// <summary>
    /// Runs a solo game from scanning to fighting. Switches the gun and the target on only while fighting, so
    /// nothing can be shot or do any shooting behind a menu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SoloSession : MonoBehaviour, ISoloSession
    {
        private const string MovesSeenKey = "ARShooter.MovesSeen";

        [Tooltip("The gun (GunController on Player).")]
        [SerializeField] private GunController _gun;

        [Tooltip("The Gun Rig under the AR camera, hidden behind menus.")]
        [SerializeField] private GameObject _gunRig;

        [Tooltip("The practice target.")]
        [SerializeField] private PracticeTarget _target;

        [Tooltip("Component with the player's health (PlayerHealth on Player).")]
        [SerializeField] private MonoBehaviour _health;

        [Tooltip("Component that knows how the guided scan is going (RoomScanner on App).")]
        [SerializeField] private MonoBehaviour _scan;

        private IPlayerHealth _playerHealth;
        private SoloFlow _flow;
        private IRoomScan _roomScan;

        public event Action<SoloStep> StepChanged;

        public SoloStep Step => _flow != null ? _flow.Step : SoloStep.Scan;

        public bool RoomReady => _roomScan != null && _roomScan.Stage == ScanStage.Done;

        void Awake()
        {
            _playerHealth = _health as IPlayerHealth;
            _roomScan = _scan as IRoomScan;
            _flow = new SoloFlow(PlayerPrefs.GetInt(MovesSeenKey, 0) == 1);
            if (_gun == null || _gunRig == null || _target == null)
            {
                Fail("Gun, Gun Rig and Target must all be set.");
                return;
            }

            if (_roomScan == null)
            {
                Fail("Scan needs a component that implements IRoomScan (RoomScanner on App).");
                return;
            }

            if (_playerHealth == null) Fail("Health needs a component that implements IPlayerHealth (PlayerHealth on Player).");
        }

        void OnEnable()
        {
            if (_playerHealth == null) return;
            _playerHealth.WentOut += ApplyStep;
            _playerHealth.Returned += ApplyStep;
        }

        void OnDisable()
        {
            if (_playerHealth == null) return;
            _playerHealth.WentOut -= ApplyStep;
            _playerHealth.Returned -= ApplyStep;
        }

        void Start() => ApplyStep();

        public void Next()
        {
            if (Step == SoloStep.Scan && !RoomReady) return;
            bool seenBefore = _flow.MovesSeen;
            _flow.Next();
            if (!seenBefore && _flow.MovesSeen)
            {
                PlayerPrefs.SetInt(MovesSeenKey, 1);
                PlayerPrefs.Save();
            }

            ApplyStep();
            StepChanged?.Invoke(_flow.Step);
        }

        public void ChooseGun(int loadoutIndex)
        {
            if (Step != SoloStep.Guns) return;
            _gun.SelectWeapon(loadoutIndex);
            Next();
        }

        public void ReturnToGuns()
        {
            if (!_flow.TryReturnToGuns()) return;
            ApplyStep();
            StepChanged?.Invoke(_flow.Step);
        }

        private void ApplyStep()
        {
            bool fighting = Step == SoloStep.Fight;
            bool canShoot = fighting && !_playerHealth.IsOut;
            _gun.enabled = canShoot && _gun.IsReady;
            _gunRig.SetActive(fighting);
            _target.enabled = canShoot && _target.IsReady;
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(SoloSession)}: {message}", this);
            enabled = false;
        }

        void OnValidate()
        {
            _health = InterfaceField.Resolve<IPlayerHealth>(_health);
            _scan = InterfaceField.Resolve<IRoomScan>(_scan);
        }
    }
}
