using UnityEngine;

namespace ARShooter.App
{
    /// <summary>App-wide phone settings applied once at start: keep the screen awake and set the frame rate.</summary>
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public sealed class AppBootstrap : MonoBehaviour
    {
        [Tooltip("Frames per second to aim for. ARCore's camera runs at 30; 60 keeps the gun and effects smooth.")]
        [SerializeField, Min(30)] private int _targetFrameRate = 60;

        void Awake()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Application.targetFrameRate = _targetFrameRate;
        }
    }
}
