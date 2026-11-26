/*
 * BY: CIARAN MCILVANEY
 * Level Exit Trigger Script
 *
 * Detects when the player reaches the end of the level.
 */

using UnityEngine;

public class LevelExitTrigger : MonoBehaviour
{
    [Header("Game Manager")]

    // Script that controls the win and lose screens
    [SerializeField] private GameOverManager gameOverManager;

    private void OnTriggerEnter(Collider other)
    {
        // Checks if the object entering has our player controller
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // Only the player should be able to win the level
        if (player == null || !player.CompareTag("Player"))
        {
            return;
        }

        // Tells the Game Manager that the player has won
        if (gameOverManager != null)
        {
            gameOverManager.TriggerWin();
        }
    }
}
