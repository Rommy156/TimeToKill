/*
 * BY: CIARAN MCILVANEY
 * Door Locked Trigger Script
 *
 * Shows an Access Denied message when the player approaches a door that has not been unlocked yet.
 */

using UnityEngine;

public class DoorLockedTrigger : MonoBehaviour
{
    [Header("Door References")]

    // The script controlling the red and green door indicator but also used to check if the door is unlocked
    [SerializeField] private DoorStatusLight doorStatusLight;


    [Header("UI References")]

    // The Access Denied popup made in Canvas
    [SerializeField] private GameObject accessDeniedPopup;

    private void Start()
    {
        // Make sure the popup is hidden when the level starts
        accessDeniedPopup.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is our player
        if (other.CompareTag("Player"))
        {
            // If the door is already unlocked then do nothing
            if (doorStatusLight.IsUnlocked)
            {
                return;
            }

            // The door is still locked so show the message
            if (accessDeniedPopup != null)
            {
                accessDeniedPopup.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the player is leaving the trigger area
        if (other.CompareTag("Player"))
        {
            // Hide the popup when the player walks away
            if (accessDeniedPopup != null)
            {
                accessDeniedPopup.SetActive(false);
            }
        }
    }

    private void Update()
    {
        // If the door becomes unlocked while the popup is visible then hide the message immediately
        if (doorStatusLight.IsUnlocked && accessDeniedPopup.activeSelf)
        {
            accessDeniedPopup.SetActive(false);
        }
    }
}
