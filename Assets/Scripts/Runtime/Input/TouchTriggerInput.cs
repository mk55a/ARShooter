using UnityEngine;
using UnityEngine.InputSystem;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

namespace ARShooter.Controls
{
    /// <summary>
    /// The trigger is held while any finger is on the screen, except fingers that started on a HUD button.
    /// Any finger works, so you can shoot with either thumb. In the Editor the left mouse button does the same.
    /// Reads the touch list once per frame (order -100, before the gun) without allocating.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class TouchTriggerInput : MonoBehaviour, ITriggerInput
    {
        [Tooltip("Optional: the HUD (HudView), so touches that start on its buttons do not fire.")]
        [SerializeField] private MonoBehaviour _pointerBlocker;

        private IPointerBlocker _blocker;
        private bool _mouseStartedOnControl;

        public bool IsHeld { get; private set; }

        void Awake()
        {
            _blocker = _pointerBlocker as IPointerBlocker;
            if (_pointerBlocker != null && _blocker == null)
            {
                Debug.LogError($"{nameof(TouchTriggerInput)}: Pointer Blocker must implement IPointerBlocker (HudView).", this);
            }
        }

        void OnEnable() => EnhancedTouch.EnhancedTouchSupport.Enable();

        void OnDisable()
        {
            EnhancedTouch.EnhancedTouchSupport.Disable();
            IsHeld = false;
        }

        void Update()
        {
            bool held = false;
            var touches = EnhancedTouch.Touch.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                if (!StartsOnControl(touches[i].startScreenPosition))
                {
                    held = true;
                    break;
                }
            }

            Mouse mouse = Mouse.current;
            if (!held && mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    _mouseStartedOnControl = StartsOnControl(mouse.position.ReadValue());
                }

                held = mouse.leftButton.isPressed && !_mouseStartedOnControl;
            }

            IsHeld = held;
        }

        private bool StartsOnControl(Vector2 screenPosition) =>
            _blocker != null && _blocker.IsOverControl(screenPosition);

        void OnValidate() => _pointerBlocker = InterfaceField.Resolve<IPointerBlocker>(_pointerBlocker);
    }
}
