using ARShooter.Core.Weapons;
using NUnit.Framework;

namespace ARShooter.Tests
{
    public sealed class GunStateTests
    {
        private const float Frame = 1f / 60f;

        [Test]
        public void Tap_FiresExactlyOneShot()
        {
            var gun = new GunState(new TestWeaponSettings());

            Assert.AreEqual(1, gun.Tick(Frame, true).Shots);
            Assert.AreEqual(0, gun.Tick(Frame, false).Shots);
            Assert.AreEqual(9, gun.Rounds);
        }

        [Test]
        public void HoldingAutomatic_FiresAtRoundsPerMinute()
        {
            // 480 rpm = one shot per 0.125 s. Frame times of 1/64 s are exact in binary, so there is no rounding
            // drift: holding for 1 s fires at t = 0, 0.125, ... 0.875 = 8 shots.
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 100, RoundsPerMinute = 480f });
            int shots = 0;
            for (int i = 0; i < 64; i++)
            {
                shots += gun.Tick(1f / 64f, true).Shots;
            }

            Assert.AreEqual(8, shots);
        }

        [Test]
        public void FireRate_IsTheSameAtLowAndHighFrameRates()
        {
            int ShotsOverOneSecond(int fps)
            {
                var gun = new GunState(new TestWeaponSettings { MagazineSize = 100, RoundsPerMinute = 480f });
                int total = 0;
                for (int i = 0; i < fps; i++)
                {
                    total += gun.Tick(1f / fps, true).Shots;
                }

                return total;
            }

            Assert.AreEqual(8, ShotsOverOneSecond(32));
            Assert.AreEqual(8, ShotsOverOneSecond(128));
        }

        [Test]
        public void HoldingSemiAutomatic_FiresOnlyOnce()
        {
            var gun = new GunState(new TestWeaponSettings { FireMode = FireMode.SemiAutomatic });
            int shots = 0;
            for (int i = 0; i < 120; i++)
            {
                shots += gun.Tick(Frame, true).Shots;
            }

            Assert.AreEqual(1, shots);
        }

        [Test]
        public void HoldingStopsWhenMagazineIsEmpty()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 5, AutoReload = false });
            int shots = 0;
            for (int i = 0; i < 300; i++)
            {
                shots += gun.Tick(Frame, true).Shots;
            }

            Assert.AreEqual(5, shots);
            Assert.AreEqual(0, gun.Rounds);
        }

        [Test]
        public void EmptyingTheMagazine_StartsAutoReload_ThenRefills()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 1, ReloadSeconds = 0.5f });

            GunTickResult fired = gun.Tick(Frame, true);
            Assert.AreEqual(1, fired.Shots);
            Assert.IsTrue(fired.ReloadStarted);
            Assert.IsTrue(gun.IsReloading);

            bool finished = false;
            for (int i = 0; i < 40 && !finished; i++)
            {
                finished = gun.Tick(Frame, false).ReloadFinished;
            }

            Assert.IsTrue(finished);
            Assert.AreEqual(1, gun.Rounds);
        }

        [Test]
        public void CannotFireWhileReloading()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 2, ReloadSeconds = 1f });
            gun.Tick(Frame, true);
            gun.Tick(Frame, false);
            Assert.IsTrue(gun.TryStartReload());

            Assert.AreEqual(0, gun.Tick(Frame, true).Shots);
        }

        [Test]
        public void PressingOnEmpty_IsDryFire()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 1, AutoReload = false });
            gun.Tick(Frame, true);
            gun.Tick(Frame, false);

            GunTickResult result = gun.Tick(Frame, true);
            Assert.IsTrue(result.DryFire);
            Assert.AreEqual(0, result.Shots);
        }

        [Test]
        public void ReloadOnFullMagazine_IsRefused()
        {
            var gun = new GunState(new TestWeaponSettings());
            Assert.IsFalse(gun.TryStartReload());
        }

        [Test]
        public void ResetHandling_WithFingerDown_DoesNotFireUntilRepressed()
        {
            var gun = new GunState(new TestWeaponSettings { FireMode = FireMode.SemiAutomatic });
            gun.ResetHandling(true);

            Assert.AreEqual(0, gun.Tick(Frame, true).Shots);
            gun.Tick(Frame, false);
            Assert.AreEqual(1, gun.Tick(Frame, true).Shots);
        }

        [Test]
        public void SpreadGrowsWhileFiring_AndRecovers()
        {
            var settings = new TestWeaponSettings { MagazineSize = 100 };
            var gun = new GunState(settings);
            for (int i = 0; i < 30; i++)
            {
                gun.Tick(Frame, true);
            }

            Assert.Greater(gun.CurrentSpreadDegrees, settings.BaseSpreadDegrees);
            for (int i = 0; i < 300; i++)
            {
                gun.Tick(Frame, false);
            }

            Assert.AreEqual(settings.BaseSpreadDegrees, gun.CurrentSpreadDegrees, 0.01f);
        }
    }
}
