using System;
using UnityEngine;

namespace ARShooter.Core.Weapons
{
    /// <summary>
    /// Recoil that moves where you hit. In AR the camera is the real phone, so the game cannot tip your view up;
    /// instead the aim point leaves the middle of the screen and settles back, and the player pulls the phone
    /// down to hold it on the target.
    /// </summary>
    public sealed class AimClimb
    {
        private int _shot;
        private float _sinceShot = float.MaxValue;

        /// <summary>How far the aim is pushed off the middle, in degrees: x = right, y = up.</summary>
        public Vector2 Degrees { get; private set; }

        /// <param name="scale">1 = full recoil; less while aiming down the sight.</param>
        public void AddShot(IRecoilSettings gun, float scale)
        {
            if (gun == null) throw new ArgumentNullException(nameof(gun));
            _shot = _sinceShot > gun.PatternResetSeconds ? 0 : _shot + 1;
            _sinceShot = 0f;
            Vector2 push = RecoilPattern.Push(_shot, gun.ClimbPerShotDegrees, gun.DriftPerShotDegrees) * scale;
            Degrees = Vector2.ClampMagnitude(Degrees + push, gun.MaxClimbDegrees);
        }

        public void Tick(float recoveryRate, float deltaTime)
        {
            _sinceShot += deltaTime;
            Degrees *= (float)Math.Exp(-recoveryRate * deltaTime);
        }

        public void Reset()
        {
            Degrees = Vector2.zero;
            _sinceShot = float.MaxValue;
        }

        /// <summary>The turn, seen from the camera, that takes the middle of the screen to the aim point.</summary>
        public Quaternion Turn => Quaternion.Euler(-Degrees.y, Degrees.x, 0f);
    }
}
