using System;

namespace ARShooter.Core.Combat
{
    public enum TargetPhase
    {
        /// <summary>Not in the room; waits to come back.</summary>
        Away = 0,
        Appearing = 1,
        /// <summary>In the open and harmless: the moment to shoot it.</summary>
        Watching = 2,
        /// <summary>About to fire; the player can see it coming.</summary>
        Warning = 3,
    }

    public enum TargetSignal
    {
        None = 0,
        Appear = 1,
        Warn = 2,
        Fire = 3,
        Leave = 4,
    }

    public interface ITargetCycleSettings
    {
        float AwaySeconds { get; }
        float AppearSeconds { get; }
        float WatchSecondsMin { get; }
        float WatchSecondsMax { get; }
        float WarningSeconds { get; }
        int ShotsBeforeMoving { get; }
    }

    /// <summary>
    /// The practice target's rhythm: come in, watch, warn, fire, and after a few shots move somewhere else. It
    /// always warns before firing, so ducking or stepping aside in time is a skill and not luck.
    /// </summary>
    public sealed class TargetCycle
    {
        private readonly ITargetCycleSettings _settings;
        private readonly Random _random;
        private float _left;
        private int _shotsLeft;

        public TargetCycle(ITargetCycleSettings settings, int seed)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _random = new Random(seed);
            SendAway();
        }

        public TargetPhase Phase { get; private set; }

        /// <summary>0..1 through the current phase.</summary>
        public float Progress => _length > 0f ? 1f - Math.Max(_left, 0f) / _length : 1f;

        private float _length;

        public TargetSignal Tick(float deltaTime)
        {
            _left -= deltaTime;
            if (_left > 0f) return TargetSignal.None;

            switch (Phase)
            {
                case TargetPhase.Away:
                    _shotsLeft = Math.Max(_settings.ShotsBeforeMoving, 1);
                    Enter(TargetPhase.Appearing, _settings.AppearSeconds);
                    return TargetSignal.Appear;
                case TargetPhase.Appearing:
                    Enter(TargetPhase.Watching, NextWatch());
                    return TargetSignal.None;
                case TargetPhase.Watching:
                    if (_shotsLeft <= 0)
                    {
                        SendAway();
                        return TargetSignal.Leave;
                    }

                    Enter(TargetPhase.Warning, _settings.WarningSeconds);
                    return TargetSignal.Warn;
                default:
                    _shotsLeft--;
                    Enter(TargetPhase.Watching, NextWatch());
                    return TargetSignal.Fire;
            }
        }

        /// <summary>Destroyed, or could not find a place: wait and come back.</summary>
        public void SendAway() => Enter(TargetPhase.Away, _settings.AwaySeconds);

        private float NextWatch()
        {
            float min = _settings.WatchSecondsMin;
            return min + (float)_random.NextDouble() * Math.Max(_settings.WatchSecondsMax - min, 0f);
        }

        private void Enter(TargetPhase phase, float seconds)
        {
            Phase = phase;
            _length = seconds;
            _left = seconds;
        }
    }
}
