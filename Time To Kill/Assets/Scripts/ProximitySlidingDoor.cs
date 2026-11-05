/*
 * BY: CIARAN MCILVANEY
 * Proximity Sliding Door
 * 
 * This script makes a door slide open when the player gets close enough.
 */

using System.Collections;
using UnityEngine;

public class ProximitySlidingDoor : MonoBehaviour
{
    // The door that will be moved
    [SerializeField] private Transform door;

    // An empty object where the door will move too when opening
    [SerializeField] private Transform openPoint;

    [Header("Door Settings")]

    // How long the door takes to open
    [SerializeField] private float openTime;

    // How long the door takes to close
    [SerializeField] private float closeTime;

    // How long the door waits after the player leaves the trigger area
    [SerializeField] private float closeDelay;

    // Remembers wherre the door starts and where it needs to open
    private Vector3 closedPosition;
    private Vector3 openPosition;

    // Keeps track of the doors movement and closing countdown
    private Coroutine movementCoroutine;
    private Coroutine closeCoroutine;

    private void Start()
    {
        // Remember where the door starts
        closedPosition = door.position;

        // Remember where the door wants to open too
        openPosition = openPoint.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the player
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // If it is not the player then do nothing
        if (player == null)
        {
            return;
        }

        // If the door was about to close then cancel that countdown
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

        // Open the door
        MoveDoor(openPosition, openTime);
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the object leaving the trigger is the player
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // Ignore anything that is not the player
        if (player == null)
        {
            return;
        }

        // Start waiting before closing the door
        closeCoroutine = StartCoroutine(CloseAfterDelay());
    }

    private IEnumerator CloseAfterDelay()
    {
        // Wait for however long set
        yield return new WaitForSeconds(closeDelay);

        closeCoroutine = null;

        // Once the waiting is done then close the door
        MoveDoor(closedPosition, closeTime);
    }

    private void MoveDoor(Vector3 targetPosition, float duration)
    {
        // If the door is already moving then stop that movement
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        // Start moving towards the new position
        movementCoroutine = StartCoroutine(SlideDoor(targetPosition, duration));
    }

    private IEnumerator SlideDoor(Vector3 targetPosition, float duration)
    {
        // Remember where the door currently is
        Vector3 startPosition = door.position;

        // Keeps track of how long the door has been moving
        float timer = 0f;

        // Prevent accidentally dividing by zero
        duration = Mathf.Max(0.01f, duration);

        // Keep moving until the animation has finished
        while (timer < duration)
        {
            // Add the time that passed since the previous frame
            timer += Time.deltaTime;

            // Work out how far through the movement it is
            float progress = Mathf.Clamp01(timer / duration);

            // Make the movement start and stop more smoothly
            progress = Mathf.SmoothStep(0f, 1f, progress);

            // Move the door towards its target position
            door.position = Vector3.Lerp(startPosition, targetPosition, progress);

            // Wait until the next frame
            yield return null;
        }

        // Make sure the door finishes exactly where it should
        door.position = targetPosition;

        movementCoroutine = null;
    }
}
