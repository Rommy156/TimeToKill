/*
 * BY: CIARAN MCILVANEY
 * Spike Trap Hit Detection
 * 
 * Checks if the player is standing on the spike trap, and if the spikes are currently dangerous count it as the player being hit
 */

using UnityEngine;

public class SpikeTrapHitDetection : MonoBehaviour
{
    ////////////////////////////
    [SerializeField] private TemporaryRespawn respawnPoint;
    ////////////////////////////
    
    // This is the main spike trap script and is used to check if the spikes are dangerous 
    [SerializeField] private SpikeTrapController spikeTrap;

    private void OnTriggerStay(Collider other)
    {
        // Check if the object inside the trigger has a CharacterController (Our Character does)
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // Check if the spikes are currently dangerous
        if (spikeTrap.IsDangerous)
        {
            respawnPoint.RespawnPlayer();
        }
    }

}
