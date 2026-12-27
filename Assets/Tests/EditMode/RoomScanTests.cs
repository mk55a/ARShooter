using ARShooter.Core.Scanning;
using NUnit.Framework;
using UnityEngine;

namespace ARShooter.Tests
{
    public sealed class RoomScanTests
    {
        private const float Dt = 0.125f;

        private sealed class Settings : IScanSettings, IScanHelpSettings
        {
            public float FloorArea => 0.5f;
            public float PointDownDegrees => 30f;
            public float SidestepWidth => 0.5f;
            public int DetailPoints => 20;
            public float DetailSeconds => 1f;
            public float ShowAtLeast => 1f;
            public float GiveUpAfter => 10f;
            public float HelpAfter => 0.5f;
            public float HelpAtLeast => 1f;
        }

        private RoomScan _scan;
        private ScanReading _phone;

        [SetUp]
        public void SetUp()
        {
            _scan = new RoomScan(new Settings());
            _phone = new ScanReading { Tracking = true, Forward = new Vector3(0f, -0.7f, 0.7f) };
        }

        private void Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Dt) _scan.Tick(Dt, _phone);
        }

        private void FinishFloor()
        {
            _phone.FloorArea = 0.6f;
            Wait(1f);
            Assert.AreEqual(ScanStage.Sidestep, _scan.Stage);
        }

        [Test]
        public void PointingAtTheFloor_StillLeavesTimeToReadTheInstruction()
        {
            Wait(0.75f);
            Assert.AreEqual(ScanStage.Floor, _scan.Stage);
            Wait(0.25f);
            Assert.AreEqual(ScanStage.Sidestep, _scan.Stage);
        }

        [Test]
        public void TurningAndWalkingForward_DoNotCountAsSidestepping()
        {
            FinishFloor();
            _phone.Position = new Vector3(0f, 0f, 1.5f);
            _phone.Forward = Vector3.right;
            Wait(3f);
            Assert.AreEqual(ScanStage.Sidestep, _scan.Stage);
            Assert.AreEqual(0.5f, _scan.ProgressOf(ScanStage.Sidestep), 0.001f);   // the half for the floor
        }

        [Test]
        public void Sidestepping_KeepsGoingUntilTheFloorShowsUp()
        {
            Wait(1f);
            _phone.Position = Vector3.right;
            Wait(2f);
            Assert.AreEqual(ScanStage.Sidestep, _scan.Stage);
            _phone.FloorArea = 0.6f;
            Wait(Dt);
            Assert.AreEqual(ScanStage.Details, _scan.Stage);
        }

        [Test]
        public void HalfAStepEachWay_AddsUp()
        {
            FinishFloor();
            _phone.Position = new Vector3(-0.25f, 0f, 0f);
            Wait(1f);
            Assert.AreEqual(ScanStage.Sidestep, _scan.Stage);
            _phone.Position = new Vector3(0.25f, 0f, 0f);
            Wait(Dt);
            Assert.AreEqual(ScanStage.Details, _scan.Stage);
        }

        [Test]
        public void LookingAtDetailsLongEnough_FinishesTheScan()
        {
            FinishFloor();
            _phone.Position = Vector3.right;
            Wait(1f);
            _phone.DetailPoints = 5;
            Wait(2f);
            Assert.AreEqual(ScanStage.Details, _scan.Stage);
            _phone.DetailPoints = 30;
            Wait(1f);
            Assert.AreEqual(ScanStage.Done, _scan.Stage);
            Assert.IsTrue(_scan.FloorFound);
        }

        [Test]
        public void Progress_NeverPassesTheEndOfTheBar()
        {
            FinishFloor();
            _phone.Position = Vector3.right;
            Wait(1f);
            _phone.DetailPoints = 30;
            for (int i = 0; i < 3; i++)
            {
                _scan.Tick(0.45f, _phone);
                Assert.LessOrEqual(_scan.ProgressOf(ScanStage.Details), 1f);
            }
        }

        [Test]
        public void ABadRoom_NeverTrapsThePlayer()
        {
            Wait(30f);
            Assert.AreEqual(ScanStage.Done, _scan.Stage);
            Assert.IsFalse(_scan.FloorFound);
        }

        [Test]
        public void WhileThePhoneIsLost_TimeStandsStill()
        {
            _phone.Tracking = false;
            Wait(60f);
            Assert.AreEqual(ScanStage.Floor, _scan.Stage);
        }

        [Test]
        public void Progress_NeverGoesBack()
        {
            _phone.Forward = Quaternion.Euler(15f, 0f, 0f) * Vector3.forward;
            Wait(Dt);
            _phone.Forward = Vector3.forward;
            Wait(Dt);
            Assert.AreEqual(0.5f, _scan.ProgressOf(ScanStage.Floor), 0.001f);
            Assert.AreEqual(0f, _scan.ProgressOf(ScanStage.Details));
        }

        [Test]
        public void Skip_EndsTheScan()
        {
            _scan.Skip();
            Assert.AreEqual(ScanStage.Done, _scan.Stage);
            Assert.AreEqual(1f, _scan.ProgressOf(ScanStage.Floor));
        }

        [Test]
        public void Help_IgnoresAHiccup_ButStaysLongEnoughToRead()
        {
            var help = new ScanHelp(new Settings());
            help.Tick(Dt, ScanProblem.TooFast);
            help.Tick(Dt, ScanProblem.None);
            Assert.AreEqual(ScanProblem.None, help.Shown);

            for (int i = 0; i < 5; i++) help.Tick(Dt, ScanProblem.TooDark);
            Assert.AreEqual(ScanProblem.TooDark, help.Shown);
            for (int i = 0; i < 7; i++) help.Tick(Dt, ScanProblem.None);
            Assert.AreEqual(ScanProblem.TooDark, help.Shown);
            help.Tick(Dt, ScanProblem.None);
            Assert.AreEqual(ScanProblem.None, help.Shown);
        }
    }
}
