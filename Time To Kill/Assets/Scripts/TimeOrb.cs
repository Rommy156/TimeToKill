using UnityEngine;
public class TimeOrb : MonoBehaviour
{
    [SerializeField] private float timeToAdd = 5f;
    [SerializeField] private GameTimer gameTimer;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameTimer.AddTime(timeToAdd);
            Destroy(gameObject);
        }
    }
}