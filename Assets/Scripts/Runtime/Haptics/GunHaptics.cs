using System;
using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.Haptics
{
    /// <summary>
    /// A short buzz for each shot, so you feel the recoil: the phone is the gun you are holding. Length and
    /// strength come from the weapon. Talks to Android directly because Unity's own Handheld.Vibrate always runs
    /// for half a second. The call is prepared once, so a shot allocates nothing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GunHaptics : MonoBehaviour
    {
        [Tooltip("The gun to listen to (GunController).")]
        [SerializeField] private MonoBehaviour _gun;

        private IGunReadout _readout;

        void Awake()
        {
            _readout = _gun as IGunReadout;
            if (_readout != null) return;
            Debug.LogError($"{nameof(GunHaptics)}: Gun needs a component that implements IGunReadout (GunController).", this);
            enabled = false;
        }

        void OnEnable()
        {
            if (_readout == null) return;
            _readout.Fired += OnFired;
            _readout.WeaponChanged += Prepare;
        }

        void OnDisable()
        {
            if (_readout == null) return;
            _readout.Fired -= OnFired;
            _readout.WeaponChanged -= Prepare;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private const string VibrateSignature = "(Landroid/os/VibrationEffect;)V";

        private AndroidJavaObject _vibrator;
        private AndroidJavaObject _effect;
        private IntPtr _vibrate;
        private readonly jvalue[] _arguments = new jvalue[1];

        private void Prepare()
        {
            WeaponDefinition weapon = _readout.Current;
            Release();
            if (weapon.BuzzMilliseconds <= 0) return;

            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            if (_vibrator == null || !_vibrator.Call<bool>("hasVibrator")) { Release(); return; }

            using var effects = new AndroidJavaClass("android.os.VibrationEffect");
            _effect = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)weapon.BuzzMilliseconds,
                Mathf.Clamp(Mathf.RoundToInt(weapon.BuzzStrength * 255f), 1, 255));
            _vibrate = AndroidJNIHelper.GetMethodID(_vibrator.GetRawClass(), "vibrate", VibrateSignature);
            _arguments[0].l = _effect.GetRawObject();
        }

        private void OnFired(ShotInfo shot)
        {
            if (_effect != null) AndroidJNI.CallVoidMethod(_vibrator.GetRawObject(), _vibrate, _arguments);
        }

        private void Release()
        {
            _effect?.Dispose();
            _vibrator?.Dispose();
            _effect = null;
            _vibrator = null;
        }

        void OnDestroy() => Release();

        /// <summary>Never called: Unity adds the vibrate permission to the app only when it finds this call in the code.</summary>
        private static void AskForPermission() => Handheld.Vibrate();
#else
        private void Prepare() { }

        private void OnFired(ShotInfo shot) { }
#endif
    }
}
