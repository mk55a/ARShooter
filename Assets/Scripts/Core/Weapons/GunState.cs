using System;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// One gun's rules in one place: trigger handling (tap fires one round, holding keeps firing on automatic
    /// guns), fire rate, magazine, reload and spread. Pure C#, so every rule is unit tested; the runtime only
    /// feeds it the trigger state and frame time and reacts to the <see cref="GunTickResult"/>.
    /// </summary>
    public sealed class GunState
    {
        /// <summary>Safety cap so a huge frame spike cannot dump a whole magazine in one frame.</summary>
        public const int MaxShotsPerTick = 4;

        private readonly IWeaponSettings _settings;
        private readonly Magazine _magazine;
        private readonly FireRateLimiter _limiter = new FireRateLimiter();
        private readonly SpreadBloom _bloom;
        private readonly float _shotInterval;
        private float _reloadElapsed;
        private bool _wasHeld;

        public GunState(IWeaponSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            if (settings.RoundsPerMinute <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(settings), "RoundsPerMinute must be above zero.");
            }

            _magazine = new Magazine(settings.MagazineSize);
            _bloom = new SpreadBloom(settings);
            _shotInterval = 60f / settings.RoundsPerMinute;
        }

        public IWeaponSettings Settings => _settings;

        /// <summary>Rounds ready to fire: none while the magazine is out.</summary>
        public int Rounds => MagazineOut ? 0 : _magazine.Rounds;

        /// <summary>
        /// True when the player reloads by hand (tilting the phone): the gun then never starts a reload by itself.
        /// </summary>
        public bool ManualReload { get; set; }

        /// <summary>The magazine was dropped and no new one is in yet.</summary>
        public bool MagazineOut { get; private set; }

        /// <summary>A hand reload is possible: not already reloading and not full.</summary>
        public bool CanEject => !MagazineOut && !IsReloading && !_magazine.IsFull;

        private bool ReloadsItself => _settings.AutoReload && !ManualReload;

        public int MagazineSize => _magazine.Capacity;

        public bool IsReloading { get; private set; }

        /// <summary>0 at the start of a reload, 1 when done; 0 when not reloading.</summary>
        public float ReloadProgress =>
            IsReloading ? Math.Min(_reloadElapsed / Math.Max(_settings.ReloadSeconds, 0.0001f), 1f) : 0f;

        /// <summary>Cone half-angle in degrees for the next shot.</summary>
        public float CurrentSpreadDegrees => _bloom.CurrentSpreadDegrees;

        public GunTickResult Tick(float deltaTime, bool triggerHeld)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            bool reloadStarted = false;
            bool reloadFinished = false;
            bool dryFire = false;
            int shots = 0;

            if (IsReloading)
            {
                _reloadElapsed += deltaTime;
                if (_reloadElapsed >= _settings.ReloadSeconds)
                {
                    _magazine.Refill();
                    IsReloading = false;
                    _reloadElapsed = 0f;
                    reloadFinished = true;
                }
            }

            _limiter.Tick(deltaTime);
            if (!_wasHeld)
            {
                // A fresh press starts the rhythm now: time spent before the press is not credit toward shot two.
                _limiter.ClampIdle();
            }

            _bloom.Tick(deltaTime);

            bool pressed = triggerHeld && !_wasHeld;
            if (triggerHeld && !IsReloading)
            {
                if (_magazine.IsEmpty || MagazineOut)
                {
                    if (pressed)
                    {
                        dryFire = true;
                        reloadStarted = ReloadsItself && TryStartReload();
                    }
                }
                else if (_settings.FireMode == FireMode.Automatic || pressed)
                {
                    int maxShots = _settings.FireMode == FireMode.Automatic ? MaxShotsPerTick : 1;
                    while (shots < maxShots && !_magazine.IsEmpty && _limiter.TryConsume(_shotInterval))
                    {
                        _magazine.TryTakeRound();
                        _bloom.AddShot();
                        shots++;
                    }
                }
            }

            if (!triggerHeld)
            {
                _limiter.ClampIdle();
            }

            if (shots > 0 && _magazine.IsEmpty && ReloadsItself)
            {
                reloadStarted |= TryStartReload();
            }

            _wasHeld = triggerHeld;
            return new GunTickResult(shots, reloadStarted, reloadFinished, dryFire);
        }

        /// <summary>Starts a reload unless one is running or the magazine is already full.</summary>
        public bool TryStartReload()
        {
            if (IsReloading || MagazineOut || _magazine.IsFull)
            {
                return false;
            }

            IsReloading = true;
            _reloadElapsed = 0f;
            return true;
        }

        /// <summary>Hand reload, part one: drops the magazine and what was left in it.</summary>
        public bool TryEjectMagazine()
        {
            if (!CanEject) return false;
            MagazineOut = true;
            return true;
        }

        /// <summary>Hand reload, part two: a full magazine goes in.</summary>
        public bool TryInsertMagazine()
        {
            if (!MagazineOut) return false;
            MagazineOut = false;
            _magazine.Refill();
            return true;
        }

        /// <summary>Stops a reload without refilling (used when switching guns).</summary>
        public void CancelReload()
        {
            IsReloading = false;
            _reloadElapsed = 0f;
        }

        /// <summary>
        /// Call when this gun is put away and taken out again: forgets the held trigger so a finger still on
        /// the screen does not fire the new gun, and clears cooldown and bloom.
        /// </summary>
        public void ResetHandling(bool triggerHeldNow)
        {
            CancelReload();
            _limiter.Reset();
            _bloom.Reset();
            _wasHeld = triggerHeldNow;
        }
    }
}
