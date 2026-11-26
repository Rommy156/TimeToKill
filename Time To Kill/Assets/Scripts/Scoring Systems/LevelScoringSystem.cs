using UnityEngine;
public class LevelScoringSystem : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private int pointsPerMinute = 1000;
    [SerializeField] private int pointsPerSecond = 10;
    private int finalScore;
    private bool scoreCalculated;

    public int FinalScore => finalScore;
    public void CompleteLevel()
    {
        if (scoreCalculated)
        {
            return;
        }

        if (gameTimer == null)
        {
            Debug.LogError("gametimer is not assigned", this);
            return;
        }

        float remainingTime = gameTimer.GetCurrentTime();

        int totalSeconds = Mathf.FloorToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        finalScore = (minutes * pointsPerMinute) + (seconds * pointsPerSecond);

        scoreCalculated = true;

        Debug.Log("Level completed!");
        Debug.Log("Remaining Time: " + minutes + ":" + seconds.ToString("00"));
        Debug.Log("Final Score: " + finalScore);
    }

    public void ResetScore()
    {
        finalScore = 0;
        scoreCalculated = false;
    }
}
