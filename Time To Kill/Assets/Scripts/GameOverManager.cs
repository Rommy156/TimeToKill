using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    // Tells the main menu to open level selection when returning
    public static bool openLevelSelectOnLoad = false;


    [Header("Results Screens")]

    // The screen shown when the player runs out of time
    [SerializeField] private GameObject gameOverPanel;

    // The screen shown when the player finishes a level
    [SerializeField] private GameObject levelCompletePanel;


    [Header("Player")]

    // The player's movement controller
    [SerializeField] private FirstPersonController playerController;


    [Header("Timer References")]

    // The timer used by the current level
    [SerializeField] private GameTimer gameTimer;

    // Text showing how much time the player had remaining
    [SerializeField] private TMP_Text completionTimeValue;


    [Header("Gameplay UI")]

    // The Canvas containing the timer, crosshair and weapon HUD
    [SerializeField] private GameObject gameplayCanvas;


    // Makes sure the level can only end once
    private bool isGameOver;


    private void Start()
    {
        // Hide the Game Over screen when the level starts
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Hide the Level Complete screen when the level starts
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
    }


    // Called when the player runs out of time
    public void TriggerGameOver()
    {
        // Stop the screen from opening multiple times
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        // Show the Game Over screen
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Hide the regular gameplay UI
        HideGameplayUI();

        // Stop the player from moving
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Pause the game
        Time.timeScale = 0f;

        // Unlock the mouse so the player can use the buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Game Over!");
    }


    // Called when the player successfully finishes a level
    public void TriggerWin()
    {
        // Stop the level from ending multiple times
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        // Get how much time the player has left
        if (gameTimer != null)
        {
            float remainingTime = Mathf.Max(0f, gameTimer.GetCurrentTime());

            // Convert the remaining time into milliseconds
            int totalMilliseconds = Mathf.FloorToInt(remainingTime * 1000f);

            // Separate the time into minutes, seconds and milliseconds
            int minutes = totalMilliseconds / 60000;
            int seconds = (totalMilliseconds / 1000) % 60;
            int milliseconds = totalMilliseconds % 1000;

            // Update the time shown on the Level Complete screen
            if (completionTimeValue != null)
            {
                completionTimeValue.text = $"{minutes:00}:{seconds:00}.{milliseconds:000}";
            }
        }

        // Show the Level Complete screen
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        // Hide the regular gameplay UI
        HideGameplayUI();

        // Stop the player from moving
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Pause the game
        Time.timeScale = 0f;

        // Unlock the mouse so the player can use the buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Level Complete!");
    }


    // Hides the normal gameplay UI when the level ends
    private void HideGameplayUI()
    {
        if (gameplayCanvas != null)
        {
            gameplayCanvas.SetActive(false);
        }
    }


    // Restarts the current level
    public void RestartGame()
    {
        // Resume the game before restarting
        Time.timeScale = 1f;

        // Lock the mouse again for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Reload the current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    // Returns the player to the main menu
    public void ReturnToMainMenu()
    {
        // Make sure the game is no longer paused
        Time.timeScale = 1f;

        // Unlock the mouse for the main menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Load the main menu scene
        SceneManager.LoadScene("MainMenu");
    }


    // Returns the player directly to level selection
    public void ReturnToLevelSelect()
    {
        // Tell the main menu to open level selection
        openLevelSelectOnLoad = true;

        // Return using our existing main menu method
        ReturnToMainMenu();
    }
}
