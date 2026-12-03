using UnityEngine;
using UnityEngine.InputSystem;

public class DebugOverlay : MonoBehaviour
{
    [SerializeField] PlayerController player;
    bool visible = true;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            visible = !visible;
    }

    void OnGUI()
    {
        if (!visible || player == null) return;
        GUI.skin.label.fontSize = 18;
        GUI.Label(new Rect(10, 10, 480, 140),
            $"State: {player.State}\nVelocity: {player.Velocity}\nGrounded: {player.IsGrounded}\nWall: {player.WallDir}");
    }
}