namespace ARShooter.Core.Scanning
{
    /// <summary>Why the phone cannot tell where it is.</summary>
    public enum ScanProblem
    {
        None = 0,
        TooFast = 1,
        TooDark = 2,
        TooPlain = 3,
    }

    public interface IScanHelpSettings
    {
        /// <summary>Seconds a problem must last before the player is told.</summary>
        float HelpAfter { get; }

        /// <summary>Seconds a message stays up once shown.</summary>
        float HelpAtLeast { get; }
    }

    /// <summary>
    /// Turns the phone's flickering complaints into messages that can be read: a hiccup shows nothing, and a
    /// message that is up stays up for a moment.
    /// </summary>
    public sealed class ScanHelp
    {
        private readonly IScanHelpSettings _settings;
        private ScanProblem _waiting;
        private float _waitingSeconds;
        private float _shownSeconds;

        public ScanHelp(IScanHelpSettings settings) => _settings = settings;

        public ScanProblem Shown { get; private set; }

        public void Tick(float dt, ScanProblem now)
        {
            _shownSeconds += dt;
            if (now != _waiting)
            {
                _waiting = now;
                _waitingSeconds = 0f;
            }
            else
            {
                _waitingSeconds += dt;
            }

            if (now == Shown) return;
            bool lasting = now == ScanProblem.None || _waitingSeconds >= _settings.HelpAfter;
            bool read = Shown == ScanProblem.None || _shownSeconds >= _settings.HelpAtLeast;
            if (!lasting || !read) return;
            Shown = now;
            _shownSeconds = 0f;
        }
    }
}
