using UnityEngine;

public class PlayerRespawnManager : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private CharacterController playerController;

    [Header("Moving Platform Reset")]

    // Platforms that need to return to Point A
    [SerializeField] private PlayerActivatedPlatform[] platformsToReset;

    // Platforms that need to return to Point B
    [SerializeField] private PlayerActivatedPlatform[] platformsToResetToB;

    [Header("Respawn Direction")]

    // Determines if the checkpoint has a custom facing direction
    [SerializeField] private bool useCustomRespawnFacing = false;

    // Stores the direction the player should face
    [SerializeField] private float respawnYRotation = 0f;

    private bool isRespawning = false;

    [Header("Return Journey Direction")]

    [SerializeField] private bool useReturnJourneyFacing = false;

    [SerializeField] private float returnYRotation = 0f;

    // Remembers if the player has started travelling back
    private bool isReturnJourney = false;


    // Allows each checkpoint to set which platforms need to reset
    public void SetPlatformsToReset(PlayerActivatedPlatform[] platforms)
    {
        platformsToReset = platforms;

        // Clear the previous Point B platforms
        platformsToResetToB = null;
    }


    // Allows checkpoints to reset platforms to either point
    public void SetPlatformsToReset(PlayerActivatedPlatform[] platformsToA, PlayerActivatedPlatform[] platformsToB)
    {
        platformsToReset = platformsToA;
        platformsToResetToB = platformsToB;
    }

    // Allows each checkpoint to set the players respawn direction
    public void SetRespawnFacing(bool useCustomFacing, float yRotation)
    {
        useCustomRespawnFacing = useCustomFacing;
        respawnYRotation = yRotation;
    }

    // Called when the player begins their return journey
    public void BeginReturnJourney()
    {
        isReturnJourney = true;
    }

    // Allows each checkpoint to set its return journey direction
    public void SetReturnFacing(bool useReturnFacing, float yRotation)
    {
        useReturnJourneyFacing = useReturnFacing;
        returnYRotation = yRotation;
    }


    public void RespawnPlayer()
    {
        if (isRespawning)
        {
            return;
        }

        isRespawning = true;

        playerController.enabled = false;

        // Get the players movement controller
        FirstPersonController movementController = player.GetComponent<FirstPersonController>();
        
        // Reset the players momentum before respawning
        if (movementController != null)
        {
            movementController.ResetMovementOnRespawn();
        }

        // Reset the assigned platforms to Point A
        if (platformsToReset != null)
        {
            foreach (PlayerActivatedPlatform platform in platformsToReset)
            {
                if (platform != null)
                {
                    platform.ResetPlatform(true);
                }
            }
        }

        // Reset the assigned platforms to Point B
        if (platformsToResetToB != null)
        {
            foreach (PlayerActivatedPlatform platform in platformsToResetToB)
            {
                if (platform != null)
                {
                    platform.ResetPlatform(false);
                }
            }
        }

        // Move the player back to the current respawn point
        player.position = transform.position;

        // Check if player is on their return journey
        if (isReturnJourney && useReturnJourneyFacing)
        {
           player.rotation = Quaternion.Euler(0f, returnYRotation, 0f);
           
            if (movementController != null)
            {
                movementController.ResetViewOnRespawn();
            }

        }
        // Otherwise use the normal checkpoint direction
        else if (useCustomRespawnFacing)
        {
            player.rotation = Quaternion.Euler(0f, respawnYRotation, 0f);

            if (movementController != null)
            {
                movementController.ResetViewOnRespawn();
            }
        }
        else
        {
            // Use the original respawn rotation
            player.rotation = transform.rotation;
        }

        playerController.enabled = true;

        isRespawning = false;
    }
}
