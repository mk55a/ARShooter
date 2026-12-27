using ARShooter.Core.Weapons;
using UnityEngine;

namespace ARShooter.Controls
{
    /// <summary>How far and how long to tip the phone for a reload.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Tilt Reload Tuning", fileName = "TiltReloadTuning")]
    public sealed class TiltReloadTuning : ScriptableObject, ITiltReloadSettings
    {
        [Tooltip("Degrees below level at which the magazine drops. 0 = straight ahead, 90 = straight down.")]
        [SerializeField, Range(15f, 85f)] private float _ejectDegrees = 42f;

        [Tooltip("Degrees below level at which, coming back up, the new magazine goes in. Keep it well under Eject Degrees.")]
        [SerializeField, Range(0f, 80f)] private float _insertDegrees = 24f;

        [Tooltip("Seconds the phone must stay tipped down before the magazine drops. Longer = fewer accidental reloads.")]
        [SerializeField, Range(0f, 1f)] private float _holdSeconds = 0.15f;

        public float EjectDegrees => _ejectDegrees;
        public float InsertDegrees => Mathf.Min(_insertDegrees, _ejectDegrees);
        public float HoldSeconds => _holdSeconds;
    }
}
