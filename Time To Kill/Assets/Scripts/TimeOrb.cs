using UnityEngine;

public class TimeOrb : MonoBehaviour
{
    [SerializeField] private float timeToAdd = 5f;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private PickupNotification pickupNotification;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;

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

        if (pickupNotification != null)
        {
            pickupNotification.ShowTimePickup(timeToAdd);
        }

        // Play Time Orb pickup sound
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                transform.position
            );
        }

        Destroy(gameObject);
    }
}