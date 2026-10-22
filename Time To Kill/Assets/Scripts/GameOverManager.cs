using UnityEngine;
using UnityEngine.SceneManagement;
public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    private bool isGameOver;
    private void Start()
    {
        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    public void TriggerGameOver()
    {
        if (isGameOver)
            return;
        isGameOver = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f;
        Debug.Log("Game Over!");
    }
    public void TestRestart()
    {
        Debug.Log("test restart working");
    }
    public void RestartGame()
    {
        Debug.Log("Restart button clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
            );
    }
}