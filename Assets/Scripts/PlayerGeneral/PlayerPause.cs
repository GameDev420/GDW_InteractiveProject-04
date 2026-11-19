using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles pause input for each player.
/// </summary>
public class PlayerPause : MonoBehaviour
{
    [SerializeField] float pauseCooldown = 0.5f;
    float lastPauseTime = 0.0f;

    private void Awake() => lastPauseTime = -pauseCooldown;

    public void OnPauseInput(InputAction.CallbackContext context)
    {
        if (context.performed) 
        {
            if (Time.unscaledTime - lastPauseTime >= pauseCooldown)
            {
                PauseMenu.TogglePause();
                lastPauseTime = Time.unscaledTime;
            }
        }
    }
}
