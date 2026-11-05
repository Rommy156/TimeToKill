/*
 * BY: CIARAN MCILVANEY
 * Saw Damage Trigger Script
 * 
 * For now this script just checks if the player touches the saw (To be changed later by programmers)
 */

using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class SawDamageTrigger : MonoBehaviour
{
    //Duygu's change
    [SerializeField] private float penaltyAmount = 10f;
    //end
    ////////////////////////////
    //[SerializeField] private TemporaryRespawn respawnPoint;
    ////////////////////////////
    private void OnTriggerEnter(Collider other)
    {
        // Checks if the object touching the saw has a CharacterController (Aka the player)
        CharacterController player = other.GetComponentInParent<CharacterController>();
        //Duygu's change
        if (player == null)
            return;
        TimePenalty timePenalty= player.GetComponent<TimePenalty>();
        if (timePenalty==null)
        {
            Debug.LogError("player has no time penalty component");
        }
        timePenalty.ApplyPenalty(penaltyAmount);
        //end
        // If yes then simple teleport
        //respawnPoint.RespawnPlayer();
    }
}
