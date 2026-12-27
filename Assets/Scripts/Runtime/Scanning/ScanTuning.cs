using ARShooter.Core.Scanning;
using UnityEngine;

namespace ARShooter.Scanning
{
    /// <summary>How much of the room the player has to show the phone, and how patient the guide is.</summary>
    [CreateAssetMenu(menuName = "ARShooter/Scan Tuning", fileName = "ScanTuning")]
    public sealed class ScanTuning : ScriptableObject, IScanSettings, IScanHelpSettings
    {
        [Header("How much is enough")]
        [Tooltip("Square metres of floor to find. Small rooms show little clear floor, so keep it low.")]
        [SerializeField, Range(0.1f, 4f)] private float _floorArea = 0.5f;

        [Tooltip("Degrees below level from which the phone counts as pointing at the floor. 0 = straight ahead, 90 = straight down.")]
        [SerializeField, Range(5f, 80f)] private float _pointDownDegrees = 25f;

        [Tooltip("Metres to move sideways, from the leftmost to the rightmost spot. 0.5 is about one step.")]
        [SerializeField, Range(0.1f, 2f)] private float _sidestepWidth = 0.5f;

        [Tooltip("Landmarks (dots) in view, off the floor, that count as looking at something detailed.")]
        [SerializeField, Range(1, 200)] private int _detailPoints = 20;

        [Tooltip("Seconds of looking at that many landmarks.")]
        [SerializeField, Range(0f, 5f)] private float _detailSeconds = 1.2f;

        [Tooltip("Metres above the floor from which a landmark counts as a detail and not as floor.")]
        [SerializeField, Range(0f, 1f)] private float _detailAboveFloor = 0.25f;

        [Tooltip("A flat surface less than this many metres below the phone is taken for a table, not the floor.")]
        [SerializeField, Range(0f, 1.5f)] private float _floorBelowPhone = 0.6f;

        [Header("Patience")]
        [Tooltip("Seconds every step stays up, so its instruction can be read.")]
        [SerializeField, Range(0f, 6f)] private float _showAtLeast = 2.5f;

        [Tooltip("Seconds after which a step that is not working is left behind, so a bad room never traps the player.")]
        [SerializeField, Range(3f, 60f)] private float _giveUpAfter = 12f;

        [Header("Help messages")]
        [Tooltip("Seconds a problem must last before the player is told. Hides short hiccups.")]
        [SerializeField, Range(0f, 3f)] private float _helpAfter = 0.4f;

        [Tooltip("Seconds a help message stays up, so it can be read.")]
        [SerializeField, Range(0f, 5f)] private float _helpAtLeast = 1.5f;

        public float FloorArea => _floorArea;
        public float PointDownDegrees => _pointDownDegrees;
        public float SidestepWidth => _sidestepWidth;
        public int DetailPoints => _detailPoints;
        public float DetailSeconds => _detailSeconds;
        public float DetailAboveFloor => _detailAboveFloor;
        public float FloorBelowPhone => _floorBelowPhone;
        public float ShowAtLeast => _showAtLeast;
        public float GiveUpAfter => _giveUpAfter;
        public float HelpAfter => _helpAfter;
        public float HelpAtLeast => _helpAtLeast;
    }
}
