using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject respawn;

    [Header("Moving Platform Reset")]

    // Platforms that need to return to Point A
    [SerializeField] private PlayerActivatedPlatform[] platformsToReset;

    // Platforms that need to return to Point B
    [SerializeField] private PlayerActivatedPlatform[] platformsToResetToB;

    [Header("Respawn Direction")]

    // Determines if this checkpoint uses a custom facing direction
    [SerializeField] private bool useCustomRespawnFacing = false;

    // Determines which direction the player faces after respawning
    [Range(0f, 360f)]
    [SerializeField] private float respawnYRotation = 0f;

    [Header("Return Journey Direction")]

    [SerializeField] private bool useReturnJourneyFacing = false;

    [Range(0f, 360f)]
    [SerializeField] private float returnYRotation = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Move the respawn point to this checkpoint
            respawn.transform.position = transform.position;

            // Get the players respawn manager
            PlayerRespawnManager respawnManager = respawn.GetComponent<PlayerRespawnManager>();

            if (respawnManager != null)
            {
                // Tell the respawn manager where each platform needs to reset
                respawnManager.SetPlatformsToReset(platformsToReset, platformsToResetToB);

                // Tell the respawn manager which direction the player should face
                respawnManager.SetRespawnFacing(useCustomRespawnFacing, respawnYRotation);

                respawnManager.SetReturnFacing(useReturnJourneyFacing, returnYRotation);
            }
        }
    }
}
