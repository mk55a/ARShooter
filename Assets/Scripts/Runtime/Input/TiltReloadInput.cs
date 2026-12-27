using ARShooter.Core.Weapons;
using UnityEngine;

namespace ARShooter.Controls
{
    /// <summary>
    /// Reads the tilt-to-reload move from the AR camera, which is where the phone is and how it is held.
    /// In the Editor, looking down with XR Simulation (right mouse button) does the same.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TiltReloadInput : MonoBehaviour, ITiltReloadInput
    {
        [Tooltip("The AR camera (XR Origin > Camera Offset > Main Camera).")]
        [SerializeField] private Transform _phone;

        [Tooltip("Angles and timing (Tuning/TiltReloadTuning).")]
        [SerializeField] private TiltReloadTuning _tuning;

        private TiltReload _gesture;

        void Awake()
        {
            if (_phone == null) { Fail("Phone is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }
            if (_tuning == null) { Fail("Tuning is empty: assign Tuning/TiltReloadTuning."); return; }
            _gesture = new TiltReload(_tuning);
        }

        public TiltReloadAction Read(bool magazineOut, bool canEject)
        {
            if (_gesture == null) return TiltReloadAction.None;
            float below = Mathf.Asin(Mathf.Clamp(-_phone.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            return _gesture.Tick(Time.deltaTime, below, magazineOut, canEject);
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(TiltReloadInput)}: {message}", this);
            enabled = false;
        }
    }
}
