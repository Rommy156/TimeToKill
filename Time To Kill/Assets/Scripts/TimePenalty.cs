using UnityEngine;

public class TimePenalty : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    public void ApplyPenalty(float penaltyAmount)
    {
        if (gameTimer == null)
        {
            Debug.LogError("gametimer not asigned", this);
            return;
        }
        if (penaltyAmount <= 0f)
            return;
        gameTimer.RemoveTimer(penaltyAmount);
        Debug.Log("Time penalty applied: -" + penaltyAmount + "seconds");
    }
}
