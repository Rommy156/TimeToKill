
/*
 * BY: CIARAN MCILVANEY
 * Spike Trap Hit Detection
 * 
 * Checks if the player is standing on the spike trap, and if the spikes are currently dangerous count it as the player being hit
 */

using UnityEngine;

public class SpikeTrapHitDetection : MonoBehaviour
{
    //Duygu's change
    [SerializeField] private float penaltyAmount = 5f;
    private bool penaltyApplied = false;
    //end

    ////////////////////////////
    //[SerializeField] private TemporaryRespawn respawnPoint;
    ////////////////////////////

    // This is the main spike trap script and is used to check if the spikes are dangerous 
    [SerializeField] private SpikeTrapController spikeTrap;

    private void OnTriggerStay(Collider other)
    {
        // Check if the object inside the trigger has a CharacterController (Our Character does)
        CharacterController player = other.GetComponentInParent<CharacterController>();

        //Duygu's change
        if (player == null)
            return;
        //end

        // Check if the spikes are currently dangerous
        if (!spikeTrap.IsDangerous)
        {
            //Duygu's change
            penaltyApplied = false;
            return;
            //end
        }

        //Duygu's change
        if (penaltyApplied)
            return;

        TimePenalty timePenalty = player.GetComponent<TimePenalty>();

        if (timePenalty == null)
        {
            Debug.LogError("Player has no TimePenalty component");
            return;
        }

        timePenalty.ApplyPenalty(penaltyAmount);
        penaltyApplied = true;
    }

    private void OnTriggerExit(Collider other)
    {
        CharacterController player = other.GetComponentInParent<CharacterController>();

        if (player != null)
        {
            penaltyApplied = false;
        }

    }
    //end 
}

