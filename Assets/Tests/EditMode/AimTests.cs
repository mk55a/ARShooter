using ARShooter.Core.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ARShooter.Tests
{
    /// <summary>Aiming down the sight, what counts as walking, and recoil that moves the aim.</summary>
    public sealed class AimTests
    {
        private const float Dt = 1f / 60f;

        private sealed class Recoil : IRecoilSettings
        {
            public float ClimbPerShotDegrees { get; set; } = 1f;
            public float DriftPerShotDegrees { get; set; } = 0.3f;
            public float MaxClimbDegrees { get; set; } = 5f;
            public float ClimbRecoveryRate { get; set; } = 5f;
            public float PatternResetSeconds { get; set; } = 0.3f;
        }

        private sealed class Steps : IStepSettings
        {
            public float StartSpeed => 0.5f;
            public float StopSpeed => 0.25f;
            public float FollowRate => 12f;
            public float ArmLength => 0.4f;
        }

        private static void Run(AimStance stance, float seconds, bool moving = false, bool busy = false, bool comesBack = true)
        {
            for (float t = 0f; t < seconds; t += Dt) stance.Tick(Dt, moving, busy, comesBack, 0.18f);
        }

        [Test]
        public void Toggle_RaisesAndLowersTheSight()
        {
            var stance = new AimStance();
            stance.Toggle();
            Run(stance, 0.3f);
            Assert.AreEqual(1f, stance.Amount);
            stance.Toggle();
            Run(stance, 0.3f);
            Assert.AreEqual(0f, stance.Amount);
        }

        [Test]
        public void Walking_LowersTheSight_AndItComesBack()
        {
            var stance = new AimStance();
            stance.Toggle();
            Run(stance, 0.3f);
            Run(stance, 0.3f, moving: true);
            Assert.AreEqual(0f, stance.Amount);
            Assert.IsTrue(stance.Wanted);
            Run(stance, 0.3f);
            Assert.AreEqual(1f, stance.Amount);
        }

        [Test]
        public void Walking_SwitchesAimingOff_WhenItShouldNotComeBack()
        {
            var stance = new AimStance();
            stance.Toggle();
            Run(stance, 0.3f, moving: true, comesBack: false);
            Run(stance, 0.3f, comesBack: false);
            Assert.IsFalse(stance.Wanted);
            Assert.AreEqual(0f, stance.Amount);
        }

        [Test]
        public void Reloading_LowersTheSight()
        {
            var stance = new AimStance();
            stance.Toggle();
            Run(stance, 0.3f);
            Run(stance, 0.3f, busy: true);
            Assert.AreEqual(0f, stance.Amount);
        }

        [Test]
        public void Walking_IsNoticedWithinAFifthOfASecond()
        {
            var steps = new StepDetector();
            Vector3 phone = Vector3.zero;
            for (int i = 0; i < 12; i++)
            {
                phone += Vector3.right * (0.9f * Dt);
                steps.Tick(phone, Vector3.forward, Dt, new Steps());
            }

            Assert.IsTrue(steps.IsMoving);
            for (int i = 0; i < 30; i++) steps.Tick(phone, Vector3.forward, Dt, new Steps());
            Assert.IsFalse(steps.IsMoving);
        }

        [Test]
        public void TurningOnTheSpot_IsNotWalking()
        {
            // The phone at arm's length swings around the body at 0.4 m x 3 rad/s = 1.2 m/s.
            var steps = new StepDetector();
            for (int i = 0; i < 60; i++)
            {
                Vector3 forward = Quaternion.Euler(0f, 3f * Mathf.Rad2Deg * i * Dt, 0f) * Vector3.forward;
                steps.Tick(forward * 0.4f, forward, Dt, new Steps());
                Assert.IsFalse(steps.IsMoving);
            }
        }

        [Test]
        public void TurningTheWrist_AndDucking_AreNotWalking()
        {
            var steps = new StepDetector();
            for (int i = 0; i < 60; i++)
            {
                Vector3 forward = Quaternion.Euler(0f, 3f * Mathf.Rad2Deg * i * Dt, 0f) * Vector3.forward;
                steps.Tick(Vector3.down * (1.5f * i * Dt), forward, Dt, new Steps());
                Assert.IsFalse(steps.IsMoving);
            }
        }

        [Test]
        public void Recoil_PushesTheAimUp_StaysInsideItsLimit_AndSettles()
        {
            var climb = new AimClimb();
            var gun = new Recoil();
            climb.AddShot(gun, 1f);
            Assert.Greater(climb.Degrees.y, 0f);
            Assert.Greater((climb.Turn * Vector3.forward).y, 0f, "aim goes up, not down");
            for (int i = 0; i < 30; i++) climb.AddShot(gun, 1f);
            Assert.LessOrEqual(climb.Degrees.magnitude, gun.MaxClimbDegrees + 0.001f);
            for (int i = 0; i < 120; i++) climb.Tick(gun.ClimbRecoveryRate, Dt);
            Assert.Less(climb.Degrees.magnitude, 0.01f);
        }

        [Test]
        public void Recoil_IsLessWhileAiming()
        {
            var hip = new AimClimb();
            var sight = new AimClimb();
            hip.AddShot(new Recoil(), 1f);
            sight.AddShot(new Recoil(), 0.6f);
            Assert.AreEqual(hip.Degrees.y * 0.6f, sight.Degrees.y, 0.0001f);
        }

        [Test]
        public void RecoilPattern_IsTheSameEveryBurst()
        {
            var gun = new Recoil();
            Vector2 Burst(AimClimb climb)
            {
                for (int i = 0; i < 8; i++)
                {
                    climb.AddShot(gun, 1f);
                    climb.Tick(gun.ClimbRecoveryRate, 0.1f);
                }

                return climb.Degrees;
            }

            var aim = new AimClimb();
            Vector2 first = Burst(aim);
            for (int i = 0; i < 600; i++) aim.Tick(gun.ClimbRecoveryRate, Dt);
            Vector2 second = Burst(aim);
            Assert.AreEqual(first.x, second.x, 0.001f);
            Assert.AreEqual(first.y, second.y, 0.001f);
        }
    }
}
