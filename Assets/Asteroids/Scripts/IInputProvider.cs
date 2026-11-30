// =====================================================================
// INTERFACE = a contract: WHAT we need from the player, not HOW we get it.
// SOLID D (Dependency Inversion): ShipMovement, WeaponController and the game states
// depend on this interface, never on the keyboard.
// =====================================================================
public interface IInputProvider
{
    float Rotation { get; }             // -1 left, 0 nothing, +1 right
    bool Thrust { get; }                // held: push forward
    bool Fire { get; }                  // held: shoot
    bool SwitchWeaponPressed { get; }   // one frame only: next weapon
    bool UpgradePressed { get; }        // one frame only: next weapon upgrade (decorator)
    bool PausePressed { get; }          // one frame only
    bool ConfirmPressed { get; }        // one frame only: start / restart
}