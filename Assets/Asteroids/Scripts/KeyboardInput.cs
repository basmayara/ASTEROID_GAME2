using UnityEngine;

// Concrete input: the keyboard. Needs Active Input Handling = "Both" in Project Settings.
public class KeyboardInput : MonoBehaviour, IInputProvider
{

    public float Rotation => Input.GetAxisRaw("Horizontal");   // A/D or arrows -> -1, 0, +1

    // GetKey = true WHILE the key is held.
    public bool Thrust => Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Z);
    public bool Fire => Input.GetKey(KeyCode.Space);

    // GetKeyDown = true only on the single frame when the key goes down.
    public bool SwitchWeaponPressed => Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
    public bool UpgradePressed => Input.GetKeyDown(KeyCode.U);
    public bool PausePressed => Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape);
    public bool ConfirmPressed => Input.GetKeyDown(KeyCode.Return);
}