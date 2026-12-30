using ARShooter.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ARShooter.Controls
{
    /// <summary>
    /// F switches aiming on and off when you play in the Editor, where the mouse is busy shooting and turning the
    /// view. On the phone the HUD's sight button does this.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AimKeyInput : MonoBehaviour
    {
        [Tooltip("Component that runs aiming (GunAim on Player).")]
        [SerializeField] private MonoBehaviour _aim;

        private IGunAim _gunAim;

        void Awake()
        {
            _gunAim = _aim as IGunAim;
            if (_gunAim != null) return;
            Debug.LogError($"{nameof(AimKeyInput)}: Aim needs a component that implements IGunAim (GunAim on Player).", this);
            enabled = false;
        }

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame) _gunAim.Toggle();
        }

        void OnValidate() => _aim = InterfaceField.Resolve<IGunAim>(_aim);
    }
}
