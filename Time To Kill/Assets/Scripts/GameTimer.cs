
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    // this is for game timer
    [SerializeField] private float startingTime = 60f;

    // this is for UI
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image timerImage;

    // this is for timer sprites
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Sprite criticalSprite;

    // for timer state thresholds
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;

    private float currentTime;
    [SerializeField] private GameOverManager gameOverManager;
    private bool gameOverTriggered;

    private void Start()
    {
        currentTime = startingTime;
        UpdateTimerDisplay();
        UpdateTimerState();
    }

    private void Update()
    {
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerDisplay();
            UpdateTimerState();
            if (!gameOverTriggered)
            {
                gameOverTriggered = true;
                if (gameOverManager != null)
                {
                    gameOverManager.TriggerGameOver();
                }
                else
                {
                    Debug.LogError("GameOverManager is not assigned");
                }
            }
            return;
        }

        currentTime -= Time.deltaTime;
        UpdateTimerDisplay();
        UpdateTimerState();
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime - minutes * 60);
        int milliseconds = (int)((currentTime - (int)currentTime) * 1000);

        string gameTimeString = string.Format(
            "{0:00}:{1:00}.{2:000}",
            minutes,
            seconds,
            milliseconds
        );

        timerText.text = gameTimeString;
    }

    private void UpdateTimerState()
    {
        if (currentTime <= criticalTime)
        {
            timerImage.sprite = criticalSprite;
        }
        else if (currentTime <= warningTime)
        {
            timerImage.sprite = warningSprite;
        }
        else
        {
            timerImage.sprite = normalSprite;
        }
    }

    public void AddTime(float timeToAdd)
    {
        currentTime += timeToAdd;
        UpdateTimerDisplay();
        UpdateTimerState();
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
}
