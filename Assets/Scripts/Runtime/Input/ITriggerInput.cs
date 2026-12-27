namespace ARShooter.Controls
{
    /// <summary>Whether the trigger is held right now. Touch on the phone; anything else (a bot, a test) can implement it.</summary>
    public interface ITriggerInput
    {
        bool IsHeld { get; }
    }

    /// <summary>Reads the tilt-to-reload move: tip the phone down to drop the magazine, raise it to load.</summary>
    public interface ITiltReloadInput
    {
        /// <summary>Call once per frame.</summary>
        ARShooter.Core.Weapons.TiltReloadAction Read(bool magazineOut, bool canEject);
    }

    /// <summary>
    /// Answers "is this screen point on a HUD control?", so a tap on the Reload button does not also fire.
    /// Screen positions are in pixels with (0,0) at the bottom left, as the Input System gives them.
    /// </summary>
    public interface IPointerBlocker
    {
        bool IsOverControl(UnityEngine.Vector2 screenPosition);
    }
}
