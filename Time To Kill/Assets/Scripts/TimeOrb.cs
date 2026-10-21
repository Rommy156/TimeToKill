
using UnityEngine;

public class TimeOrb : MonoBehaviour
{
    [SerializeField] private float timeToAdd = 5f;
    [SerializeField] private GameTimer gameTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") && !other.transform.root.CompareTag("Player"))
            return;

        if (gameTimer == null)
        {
            Debug.LogError("TimeOrb: GameTimer is not assigned!");
            return;
        }

        gameTimer.AddTime(timeToAdd);
        Destroy(gameObject);
    }
}
