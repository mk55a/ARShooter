using System;

namespace ARShooter.Core.Weapons
{
    public enum TiltReloadAction
    {
        None = 0,

        /// <summary>The phone was tipped down: drop the magazine.</summary>
        Eject = 1,

        /// <summary>The phone came back up: the new magazine is in.</summary>
        Insert = 2,
    }

    /// <summary>Angles and timing of the tilt-to-reload move.</summary>
    public interface ITiltReloadSettings
    {
        /// <summary>Degrees below level at which the magazine drops.</summary>
        float EjectDegrees { get; }

        /// <summary>Degrees below level at which, coming back up, the new magazine goes in. Smaller than EjectDegrees.</summary>
        float InsertDegrees { get; }

        /// <summary>Seconds the phone must stay tipped down, so a quick glance at the floor does not reload.</summary>
        float HoldSeconds { get; }
    }

    /// <summary>
    /// Turns the phone's angle into a two-part reload: tip down to drop the magazine, raise to load a full one.
    /// The two angles are apart on purpose, so a shaky hand near one of them cannot eject and load repeatedly.
    /// </summary>
    public sealed class TiltReload
    {
        private readonly ITiltReloadSettings _settings;
        private float _held;

        public TiltReload(ITiltReloadSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <param name="deltaTime">Seconds since the last call.</param>
        /// <param name="degreesBelowLevel">0 = phone looks straight ahead, 90 = straight down, negative = up.</param>
        /// <param name="magazineOut">The magazine has already been dropped.</param>
        /// <param name="canEject">False while firing or when the magazine is full.</param>
        public TiltReloadAction Tick(float deltaTime, float degreesBelowLevel, bool magazineOut, bool canEject)
        {
            if (magazineOut)
            {
                _held = 0f;
                return degreesBelowLevel <= _settings.InsertDegrees ? TiltReloadAction.Insert : TiltReloadAction.None;
            }

            if (!canEject || degreesBelowLevel < _settings.EjectDegrees)
            {
                _held = 0f;
                return TiltReloadAction.None;
            }

            _held += deltaTime;
            if (_held < _settings.HoldSeconds) return TiltReloadAction.None;
            _held = 0f;
            return TiltReloadAction.Eject;
        }
    }
}
