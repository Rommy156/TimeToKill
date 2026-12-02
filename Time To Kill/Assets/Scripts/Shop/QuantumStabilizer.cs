using UnityEngine;
public class QuantumStabilizer : MonoBehaviour
{
    [SerializeField] private float timeToAdd = 10f;
    public void Use(GameTimer gameTimer)
    {
        if (gameTimer == null)
        {
            Debug.LogError("game timer is not assigned");
            return;
        }
        gameTimer.AddTime(timeToAdd);
        Debug.Log("quantum stabilizer used! Added" + timeToAdd + "seconds.");
    }
}