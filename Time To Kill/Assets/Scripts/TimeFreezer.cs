
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeFreezer : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [SerializeField] private GameTimer gameTimer;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tKey.wasPressedThisFrame)
        {
            ActivateTimeFreezer();
        }

    }

    public void ActivateTimeFreezer()
    {
        if (gameTimer == null)
        {
            Debug.LogError("GameTimer is not assigned!");
            return;
        }

        gameTimer.FreezeTimer(duration);
        Debug.Log("Time Freezer activated! Timer frozen.");

    }
}
