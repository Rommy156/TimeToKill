
/*
 * BY: CIARAN MCILVANEY
 * Player Activated Platform Script
 * 
 * This script moves a platform between Point A and Point B, the platform only starts moving when the player stands on it. 
 * Once it reaches the other side then it will stay there until the player gets off and steps back on again.
 */

using UnityEngine;

public class PlayerActivatedPlatform : MonoBehaviour
{
    // The first position the platform starts at
    [SerializeField] GameObject pointA;

    // The second position the platform moves towards
    [SerializeField] GameObject pointB;

    // The player that activates the platform
    [SerializeField] CharacterController player;

    // The collider on the platform
    [SerializeField] Collider platformCollider;

    // How fast the platform moves
    [SerializeField] float speed;

    // How long the player has to stand on the platform before it moves
    [SerializeField] float activationDelay;

    // How far below the players feet checked for the platform
    [SerializeField] float standingCheckDistance;

    // How long the player needs to be off the platform before it can activate again
    [SerializeField] float exitConfirmationTime;

    // Where the platform is currently moving towards
    private Vector3 targetPosition;

    // Keeps track of which point the platform is at
    private bool atPointA = true;

    // Checks if the platform is currently moving
    private bool isMoving = false;

    // Checks if the platform is ready for the next trip
    private bool readyToMove = true;

    // Counts how long the player has been standing on the platform
    private float activationTimer = 0f;

    // Counts how long the player has been off the platform
    private float exitTimer = 0f;


    private void Start()
    {
        // Start the platform at Point A
        transform.position = pointA.transform.position;

        // Update the physics position after moving it
        Physics.SyncTransforms();
    }


    private void Update()
    {
        // If the platform is already moving than keep moving it
        if (isMoving)
        {
            MovePlatform();
            return;
        }

        // Check if the player is standing on the platform
        bool playerStanding = IsPlayerStanding();

        // If the platform just finished a trip wait for the player to leave the platform
        if (!readyToMove)
        {
            if (!playerStanding)
            {
                exitTimer += Time.deltaTime;

                // Once the player has left the platform can be used again
                if (exitTimer >= exitConfirmationTime)
                {
                    readyToMove = true;
                    exitTimer = 0f;
                }
            }
            else
            {
                exitTimer = 0f;
            }

            return;
        }

        // If the player isnt standing on it reset the activation timer
        if (!playerStanding)
        {
            activationTimer = 0f;
            return;
        }

        // Count how long the player has been standing on the platform
        activationTimer += Time.deltaTime;

        // Once the delay is finished start moving
        if (activationTimer >= activationDelay)
        {
            activationTimer = 0f;

            // Stop the platform from activating again during this trip
            readyToMove = false;
            isMoving = true;

            // Go to the opposite point
            targetPosition = atPointA ? pointB.transform.position : pointA.transform.position;
        }
    }


    private void MovePlatform()
    {
        // Move the platform towards the target
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Check if the platform has reached its destination
        if (Vector3.Distance(transform.position, targetPosition) <= 0.01f)
        {
            // Make sure it reaches the exact position
            transform.position = targetPosition;

            // Remember which side we are now at
            atPointA = !atPointA;

            // Stop moving and wait for the player again
            isMoving = false;

            // Update the physics position after arriving
            Physics.SyncTransforms();
        }
    }


    private bool IsPlayerStanding()
    {
        // Start the check from the middle of the players collider
        Vector3 rayStart = player.bounds.center;

        // Check down to just below the player's feet
        float rayDistance = player.bounds.extents.y + standingCheckDistance;

        // Look for the solid platform directly underneath the player
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, rayDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider == platformCollider;
        }

        return false;
    }


    public void ResetPlatform()
    {
        ResetPlatform(true);
    }

    // Allows to reset the platform to either point
    public void ResetPlatform(bool resetToPointA)
    {
        // Move the platform to the selected point
        transform.position = resetToPointA ? pointA.transform.position : pointB.transform.position;

        // Remember which side the platform is now on
        atPointA = resetToPointA;

        // Reset everything so the platform can be used again
        targetPosition = transform.position;
        isMoving = false;
        readyToMove = true;
        activationTimer = 0f;
        exitTimer = 0f;

        Physics.SyncTransforms();
    }
}
