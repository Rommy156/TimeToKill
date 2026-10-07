/*
 * BY: CIARAN MCILVANEY
 * Door Controller
 * 
 * Opens the door by rotating it around its hinge
 */

using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    // How far the door rotates when it opens
    [SerializeField] private float openAngle = 90f;

    // How fast it opens
    [SerializeField] private float openSpeed = 1f;

    // Saves the rotation the door starts at
    private Quaternion closedRotation;

    // Saves the rotation the door should end when open
    private Quaternion openRotation;

    // Keeps track of if the door has already opened
    private bool hasOpened = false;


    private void Start()
    {
        // Saves the doors starting rotation
        closedRotation = transform.rotation;

        // Figures out what the open rotation should be
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }


    public void OpenDoor()
    {
        // If the door already opened then stop here
        if (hasOpened)
        {
            return;
        }
            
        // Mark the door as open
        hasOpened = true;

        // Starts the opening movement 
        StartCoroutine(OpenDoorMovement());
    }


    private IEnumerator OpenDoorMovement()
    {
        // Keep rotation the door until it is very close to the open rotation
        while (Quaternion.Angle(transform.rotation, openRotation) > 0.1f)
        {
            // Slowly rotate the door toward the open rotation every frame
            transform.rotation = Quaternion.Slerp(transform.rotation, openRotation, openSpeed * Time.deltaTime);

            // Wait until the next frame before moving the door again
            yield return null;
        }

        // Makes sure the door finished at the exact open rotation
        transform.rotation = openRotation;
    }
}
