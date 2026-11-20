using UnityEngine;
public class LevelScoringSystem : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private float pointsPerSecond = 10f;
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
            Debug.LogError("game timer is not assigned", this);
            return;
        }
        float remainingTime = gameTimer.GetCurrentTime();
        finalScore = Mathf.FloorToInt(remainingTime * pointsPerSecond);
        scoreCalculated = true;
        Debug.Log("Level completed!");
        Debug.Log("Remaining Time:" + remainingTime);
        Debug.Log("Final score:" + finalScore);
    }
}
