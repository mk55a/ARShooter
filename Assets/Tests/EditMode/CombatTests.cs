using ARShooter.Core.Combat;
using ARShooter.Core.Session;
using NUnit.Framework;
using UnityEngine;

namespace ARShooter.Tests
{
    public sealed class CombatTests
    {
        private sealed class Cycle : ITargetCycleSettings
        {
            public float AwaySeconds => 1f;
            public float AppearSeconds => 1f;
            public float WatchSecondsMin => 1f;
            public float WatchSecondsMax => 1f;
            public float WarningSeconds => 1f;
            public int ShotsBeforeMoving => 2;
        }

        [Test]
        public void FastBolt_IsCaughtBetweenFrames()
        {
            Assert.IsTrue(BoltMath.SegmentHitsSphere(new Vector3(0, 0, 5), new Vector3(0, 0, -5), Vector3.zero, 0.2f));
            Assert.IsFalse(BoltMath.SegmentHitsSphere(new Vector3(1, 0, 5), new Vector3(1, 0, -5), Vector3.zero, 0.2f));
        }

        [Test]
        public void Bolt_StopsOnlyWhenItReachesTheCover()
        {
            Assert.IsFalse(BoltMath.IsStoppedByCover(1f, 3f, 0.25f), "still flying far behind the sofa");
            Assert.IsTrue(BoltMath.IsStoppedByCover(1f, 1.2f, 0.25f), "at the sofa");
            Assert.IsFalse(BoltMath.IsStoppedByCover(3f, 1.2f, 0.25f), "the surface is behind the bolt");
        }

        [TestCase(1f, 0f, 90f)]
        [TestCase(-1f, 0f, -90f)]
        [TestCase(0f, 1f, 0f)]
        public void Bearing_TellsTheSide(float x, float z, float expected)
        {
            float bearing = HitDirection.Bearing(new Vector3(0f, -0.8f, 1f), new Vector3(5f, 1f, 5f), new Vector3(5f + x, 0f, 5f + z));
            Assert.AreEqual(expected, bearing, 0.01f);
        }

        [Test]
        public void Target_AlwaysWarnsBeforeEachShot_ThenMoves()
        {
            var cycle = new TargetCycle(new Cycle(), 1);
            var expected = new[]
            {
                TargetSignal.Appear, TargetSignal.None, TargetSignal.Warn, TargetSignal.Fire,
                TargetSignal.Warn, TargetSignal.Fire, TargetSignal.Leave, TargetSignal.Appear,
            };
            foreach (TargetSignal signal in expected) Assert.AreEqual(signal, cycle.Tick(1f));
        }

        [Test]
        public void Target_SentAway_DoesNotFire()
        {
            var cycle = new TargetCycle(new Cycle(), 1);
            cycle.Tick(1f);
            cycle.Tick(1f);
            cycle.Tick(1f);
            Assert.AreEqual(TargetPhase.Warning, cycle.Phase);
            cycle.SendAway();
            Assert.AreEqual(TargetSignal.None, cycle.Tick(0.5f));
            Assert.AreEqual(TargetSignal.Appear, cycle.Tick(0.5f));
        }

        [Test]
        public void Flow_ShowsTheMovesOnlyTheFirstTime()
        {
            var first = new SoloFlow(false);
            Assert.AreEqual(SoloStep.Moves, first.Next());
            Assert.AreEqual(SoloStep.Guns, first.Next());
            Assert.AreEqual(SoloStep.Fight, first.Next());
            Assert.IsTrue(first.TryReturnToGuns());
            Assert.AreEqual(SoloStep.Fight, first.Next());

            Assert.AreEqual(SoloStep.Guns, new SoloFlow(true).Next());
        }
    }
}
