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
    ////////////////////////////
    [SerializeField] private TemporaryRespawn respawnPoint;
    ////////////////////////////
    private void OnTriggerEnter(Collider other)
    {
        // Checks if the object touching the saw has a CharacterController (Aka the player)
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // If yes then respawn player
        respawnPoint.RespawnPlayer();

    }
}
