/*
 * BY: CIARAN MCILVANEY
 * Return Journey Trigger Script
 * 
 * Tells the respawn manager when the player begins travelling back through the level
 */

using UnityEngine;

public class ReturnJourneyTrigger : MonoBehaviour
{
    [Header("Respawn Reference")]

    // Reference to the levels respawn manager
    [SerializeField] private PlayerRespawnManager respawnManager;

    // Prevents the trigger from activating multiple times
    private bool hasActivated = false;


    private void OnTriggerEnter(Collider other)
    {
        // Make sure only the player can activate the trigger
        if (!other.CompareTag("Player") || hasActivated)
        {
            return;
        }

        // Tell the respawn manager the return journey has started
        if (respawnManager != null)
        {
            respawnManager.BeginReturnJourney();

            hasActivated = true;

            Debug.Log("Return journey activated!");
        }
    }
}
