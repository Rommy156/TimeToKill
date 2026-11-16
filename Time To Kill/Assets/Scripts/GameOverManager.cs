
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Results Screens")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;

    [Header("Player")]
    [SerializeField] private FirstPersonController playerController;

    // Makes sure game over only happens once
    private bool isGameOver;

    private void Start()
    {
        // Hides the screen when the game starts
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void TriggerGameOver()
    {
        // Stops the game over screen from opening multiple times
        if (isGameOver)
            return;

        isGameOver = true;

        // Opens our Game Over screen
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Stops the player from moving and locking the mouse
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Pauses the game
        Time.timeScale = 0f;

        // Unlocks the mouse so players can click our UI
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Game Over!");
    }

    // Called when the player successfully finishes a level
    public void TriggerWin()
    {
        // Prevents the game from ending multiple times
        if (isGameOver)
            return;

        isGameOver = true;

        // Shows the Level Complete screen
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        // Stops the player from moving
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Pauses the game
        Time.timeScale = 0f;

        // Unlocks the mouse to interact with the menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Level Complete!");
    }

    public void RestartGame()
    {
        // Resumes the game before reloading
        Time.timeScale = 1f;

        // Locks the mouse again for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Reloads the current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
