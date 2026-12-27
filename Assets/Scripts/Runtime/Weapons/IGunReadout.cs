using System;

namespace ARShooter.Weapons
{
    /// <summary>
    /// Read-only view of the held gun for the HUD, view model, audio and effects, plus the events they react
    /// to. The gun never knows who listens (Observer pattern).
    /// </summary>
    public interface IGunReadout
    {
        /// <summary>False if the gun failed its setup checks; then nothing else here may be read.</summary>
        bool IsReady { get; }

        WeaponDefinition Current { get; }
        int Rounds { get; }
        int MagazineSize { get; }
        bool IsReloading { get; }

        /// <summary>The magazine was dropped by a tilt reload and no new one is in yet.</summary>
        bool MagazineOut { get; }

        /// <summary>0..1 while reloading, 0 otherwise.</summary>
        float ReloadProgress { get; }

        /// <summary>Current accuracy cone half-angle, in degrees (for the crosshair).</summary>
        float SpreadDegrees { get; }

        /// <summary>0..1 kick from recent shots (for the view model).</summary>
        float Recoil { get; }

        event Action<ShotInfo> Fired;
        event Action ReloadStarted;
        event Action ReloadFinished;
        event Action DryFired;
        event Action MagazineEjected;
        event Action MagazineInserted;
        event Action WeaponChanged;
    }

    /// <summary>Things the HUD buttons can ask the gun to do.</summary>
    public interface IGunCommands
    {
        void RequestReload();
        void NextWeapon();

        /// <summary>Takes out the gun in this loadout slot.</summary>
        void SelectWeapon(int index);
    }
}
