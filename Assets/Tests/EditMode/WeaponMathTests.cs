using ARShooter.Core.Targets;
using ARShooter.Core.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ARShooter.Tests
{
    public sealed class WeaponMathTests
    {
        [Test]
        public void Bloom_IsCapped()
        {
            var bloom = new SpreadBloom(new TestWeaponSettings { BloomPerShotDegrees = 1f, MaxBloomDegrees = 2.5f });
            for (int i = 0; i < 10; i++)
            {
                bloom.AddShot();
            }

            Assert.AreEqual(2.5f, bloom.Bloom, 1e-5f);
        }

        [Test]
        public void Spread_ZeroAngle_KeepsDirection()
        {
            Vector3 dir = ShotSpread.Apply(Vector3.forward, Vector3.up, 0f, 0.7f, 0.3f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.forward, dir), 1e-4f);
        }

        [Test]
        public void Spread_StaysInsideCone()
        {
            for (int i = 0; i <= 10; i++)
            {
                for (int j = 0; j <= 10; j++)
                {
                    Vector3 dir = ShotSpread.Apply(Vector3.forward, Vector3.up, 3f, i / 10f, j / 10f);
                    Assert.LessOrEqual(Vector3.Angle(Vector3.forward, dir), 3.0001f);
                    Assert.AreEqual(1f, dir.magnitude, 1e-4f);
                }
            }
        }

        [Test]
        public void Spread_FullRadius_ReachesConeEdge()
        {
            Vector3 dir = ShotSpread.Apply(Vector3.forward, Vector3.up, 3f, 1f, 0.25f);
            Assert.AreEqual(3f, Vector3.Angle(Vector3.forward, dir), 1e-3f);
        }

        [Test]
        public void FireRateLimiter_DoesNotBankShotsWhileIdle()
        {
            var limiter = new FireRateLimiter();
            limiter.Tick(10f);
            limiter.ClampIdle();

            Assert.IsTrue(limiter.TryConsume(0.1f));
            Assert.IsFalse(limiter.TryConsume(0.1f));
        }

        [Test]
        public void Recoil_DecaysTowardZero()
        {
            var recoil = new RecoilKick();
            recoil.AddShot(0.5f);
            recoil.Tick(10f, 1f);
            Assert.Less(recoil.Amount, 0.001f);
        }

        [Test]
        public void Health_ReportsKillOnlyOnce()
        {
            var health = new Health(100f);
            Assert.IsFalse(health.Damage(60f));
            Assert.IsTrue(health.Damage(60f));
            Assert.IsFalse(health.Damage(10f));
            Assert.AreEqual(0f, health.Current);
        }
    }
}
