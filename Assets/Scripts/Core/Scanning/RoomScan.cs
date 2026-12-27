using UnityEngine;

namespace ARShooter.Core.Scanning
{
    public enum ScanStage
    {
        Floor = 0,
        Sidestep = 1,
        Details = 2,
        Done = 3,
    }

    public interface IScanSettings
    {
        /// <summary>Square metres of floor that are enough.</summary>
        float FloorArea { get; }

        /// <summary>Degrees below level from which the phone is pointing at the floor.</summary>
        float PointDownDegrees { get; }

        /// <summary>Metres to move sideways, from the leftmost to the rightmost spot.</summary>
        float SidestepWidth { get; }

        /// <summary>Landmarks in view that count as looking at something detailed.</summary>
        int DetailPoints { get; }

        /// <summary>Seconds of looking at that many landmarks.</summary>
        float DetailSeconds { get; }

        /// <summary>Seconds every step stays up, so its instruction can be read.</summary>
        float ShowAtLeast { get; }

        /// <summary>Seconds after which a step that is not working is left behind.</summary>
        float GiveUpAfter { get; }
    }

    /// <summary>What the phone knows this frame.</summary>
    public struct ScanReading
    {
        public bool Tracking;
        public float FloorArea;
        public Vector3 Position;
        public Vector3 Forward;
        public int DetailPoints;
    }

    /// <summary>
    /// Decides how far the player is with the guided scan: find some floor, step sideways, look at details.
    /// The phone only needs to know its own place, not the whole room, so each step asks for little and none can
    /// trap the player. The first step only asks for pointing down: phones find a surface by moving, so the floor
    /// itself is waited for during the sidestep. Time stands still while the phone has lost its place.
    /// </summary>
    public sealed class RoomScan
    {
        private readonly IScanSettings _settings;
        private float _stageSeconds;
        private float _progress;
        private float _floor;
        private Vector3 _across;
        private float _left;
        private float _right;

        public RoomScan(IScanSettings settings) => _settings = settings;

        public ScanStage Stage { get; private set; } = ScanStage.Floor;

        /// <summary>Enough floor has been seen, during its own step or any later one.</summary>
        public bool FloorFound => _floor >= 1f;

        /// <summary>How far along a step is, 0..1.</summary>
        public float ProgressOf(ScanStage stage)
        {
            if (stage < Stage) return 1f;
            return stage == Stage ? _progress : 0f;
        }

        public void Tick(float dt, in ScanReading reading)
        {
            if (Stage == ScanStage.Done || !reading.Tracking) return;

            _stageSeconds += dt;
            _floor = Mathf.Max(_floor, Share(reading.FloorArea, _settings.FloorArea));

            // Progress never goes back: a bar that shrinks reads as having done something wrong.
            _progress = Mathf.Clamp01(Mathf.Max(_progress, Measure(dt, reading)));
            if (MayMoveOn(_progress, _stageSeconds)) Enter(Stage + 1, reading);
        }

        /// <summary>The player has had enough of scanning.</summary>
        public void Skip() => Stage = ScanStage.Done;

        /// <summary>Whether the current step is over.</summary>
        /// <param name="progress">How far along the step is, 0..1.</param>
        /// <param name="seconds">How long the phone has been tracking during this step.</param>
        private bool MayMoveOn(float progress, float seconds)
        {
            // TODO(human): shape how forgiving the scan is. This version waits for all of a step or for the time limit.
            if (seconds < _settings.ShowAtLeast) return false;
            return progress >= 1f || seconds >= _settings.GiveUpAfter;
        }

        private float Measure(float dt, in ScanReading reading)
        {
            switch (Stage)
            {
                case ScanStage.Floor:
                    float down = -Mathf.Asin(Mathf.Clamp(reading.Forward.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
                    return Mathf.Max(_floor, Share(down, _settings.PointDownDegrees));
                case ScanStage.Sidestep:
                    float place = Vector3.Dot(reading.Position, _across);
                    _left = Mathf.Min(_left, place);
                    _right = Mathf.Max(_right, place);
                    // Half the bar for moving, half for the floor that moving should reveal.
                    return 0.5f * (Share(_right - _left, _settings.SidestepWidth) + _floor);
                default:
                    bool busy = reading.DetailPoints >= _settings.DetailPoints;
                    return busy ? _progress + Share(dt, _settings.DetailSeconds) : _progress;
            }
        }

        private void Enter(ScanStage stage, in ScanReading reading)
        {
            Stage = stage;
            _stageSeconds = 0f;
            _progress = 0f;
            if (stage != ScanStage.Sidestep) return;

            // Only movement across the view counts: turning on the spot or walking forward shows the phone little.
            Vector3 ahead = Vector3.ProjectOnPlane(reading.Forward, Vector3.up);
            _across = ahead.sqrMagnitude > 0.0001f ? Vector3.Cross(Vector3.up, ahead.normalized) : Vector3.right;
            _left = _right = Vector3.Dot(reading.Position, _across);
        }

        private static float Share(float value, float needed) => needed > 0f ? Mathf.Clamp01(value / needed) : 1f;
    }
}
