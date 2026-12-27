using ARShooter.Core.Weapons;
using NUnit.Framework;

namespace ARShooter.Tests
{
    public sealed class TiltReloadTests
    {
        private sealed class Settings : ITiltReloadSettings
        {
            public float EjectDegrees => 40f;
            public float InsertDegrees => 20f;
            public float HoldSeconds => 0.2f;
        }

        private readonly TiltReload _tilt = new TiltReload(new Settings());

        [Test]
        public void TiltedDownLongEnough_EjectsOnce()
        {
            Assert.AreEqual(TiltReloadAction.None, _tilt.Tick(0.125f, 50f, false, true));
            Assert.AreEqual(TiltReloadAction.Eject, _tilt.Tick(0.125f, 50f, false, true));
            Assert.AreEqual(TiltReloadAction.None, _tilt.Tick(0.125f, 50f, true, false));
        }

        [Test]
        public void AQuickGlanceDown_DoesNotEject()
        {
            _tilt.Tick(0.125f, 50f, false, true);
            _tilt.Tick(0.125f, 5f, false, true);
            Assert.AreEqual(TiltReloadAction.None, _tilt.Tick(0.125f, 50f, false, true));
        }

        [Test]
        public void WhileFiringOrFull_TiltingDoesNothing()
        {
            for (int i = 0; i < 20; i++) Assert.AreEqual(TiltReloadAction.None, _tilt.Tick(0.1f, 80f, false, false));
        }

        [Test]
        public void MagazineOut_InsertsOnlyWhenRaisedPastTheSecondAngle()
        {
            Assert.AreEqual(TiltReloadAction.None, _tilt.Tick(0.1f, 30f, true, false));
            Assert.AreEqual(TiltReloadAction.Insert, _tilt.Tick(0.1f, 19f, true, false));
        }

        [Test]
        public void ManualGun_DoesNotReloadItself_AndCannotFireWithoutAMagazine()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 1, AutoReload = true }) { ManualReload = true };
            gun.Tick(0.016f, true);
            Assert.AreEqual(0, gun.Rounds);
            Assert.IsFalse(gun.IsReloading);

            Assert.IsTrue(gun.TryEjectMagazine());
            gun.Tick(1f, false);
            GunTickResult dry = gun.Tick(1f, true);
            Assert.AreEqual(0, dry.Shots);
            Assert.IsTrue(dry.DryFire);

            Assert.IsTrue(gun.TryInsertMagazine());
            Assert.AreEqual(1, gun.Rounds);
        }

        [Test]
        public void FullMagazine_CannotBeEjected()
        {
            var gun = new GunState(new TestWeaponSettings());
            Assert.IsFalse(gun.TryEjectMagazine());
            Assert.IsFalse(gun.TryInsertMagazine());
        }

        [Test]
        public void EjectingAHalfFullMagazine_LosesItsRounds()
        {
            var gun = new GunState(new TestWeaponSettings { MagazineSize = 10 });
            gun.Tick(0.016f, true);
            gun.TryEjectMagazine();
            Assert.AreEqual(0, gun.Rounds);
        }
    }
}
