/*
 * BY: CIARAN MCILVANEY
 * Saw Damage Trigger Script
 * 
 * For now this script just checks if the player touches the saw (To be changed later by programmers)
 */

using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Checks if the object touching the saw has a CharacterController (Aka the player)
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // If yes then simple debug message
        Debug.Log("Hit the player do blah blah blah");
    }
}
