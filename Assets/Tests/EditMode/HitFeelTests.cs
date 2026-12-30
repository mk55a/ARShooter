using ARShooter.Core.Combat;
using ARShooter.Core.Targets;
using NUnit.Framework;
using UnityEngine;

namespace ARShooter.Tests
{
    public sealed class HitFeelTests
    {
        [Test]
        public void HitPitch_RunsFromFirstToLast_AndNeverFallsAsTheTargetWeakens()
        {
            Assert.AreEqual(0.9f, HitPitch.For(1f, 0.9f, 1.7f), 0.001f, "untouched");
            Assert.AreEqual(1.7f, HitPitch.For(0f, 0.9f, 1.7f), 0.001f, "about to break");
            float before = 0f;
            for (int health = 10; health >= 0; health--)
            {
                float pitch = HitPitch.For(health / 10f, 0.9f, 1.7f);
                Assert.GreaterOrEqual(pitch, before);
                before = pitch;
            }
        }

        [Test]
        public void Knock_PushesAlongTheShot_StopsAtTheLimit_AndSpringsBack()
        {
            var knock = new HitKnock();
            knock.Add(Vector3.forward, 0.07f, 0.14f);
            Assert.AreEqual(0.07f, knock.Offset.z, 0.0001f);
            for (int i = 0; i < 20; i++) knock.Add(Vector3.forward, 0.07f, 0.14f);
            Assert.AreEqual(0.14f, knock.Offset.magnitude, 0.0001f);
            knock.Tick(13f, 1f);
            Assert.Less(knock.Offset.magnitude, 0.001f);
        }

        [Test]
        public void Knock_IsTheSameAtAnyFrameRate()
        {
            var slow = new HitKnock();
            var fast = new HitKnock();
            slow.Add(Vector3.right, 0.1f, 1f);
            fast.Add(Vector3.right, 0.1f, 1f);
            slow.Tick(13f, 0.1f);
            for (int i = 0; i < 10; i++) fast.Tick(13f, 0.01f);
            Assert.AreEqual(slow.Offset.x, fast.Offset.x, 0.0001f);
        }

        [Test]
        public void Hit_SaysWhetherItBrokeTheTarget()
        {
            Assert.IsFalse(new TargetHit(Vector3.zero, Vector3.forward, 0.1f).Broke);
            Assert.IsTrue(new TargetHit(Vector3.zero, Vector3.forward, 0f).Broke);
        }
    }
}
