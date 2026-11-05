/*
 * BY: CIARAN MCILVANEY
 * Lever Interaction
 * 
 * Checks if the player is close enough to the lever. When the interaction button is pressed then the leber animation plays once and tells its door to open
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class LeverInteract : MonoBehaviour
{
    // The Animator that controls the lever animation
    [SerializeField] private Animator leverAnimator;

    // The door that this lever will open
    [SerializeField] private DoorController door;

    // The drawbridge this lever can lower
    [SerializeField] private DrawbridgeController drawbridge;

    // The button used to activate the lever
    [SerializeField] private Key interactionKey;

    // Keeps track of if the player is standing close enough to the lever
    private bool playerInRange = false;

    // Keeps tracks of if the lever has already been used
    private bool activated = false;


    private void Update()
    {
        // If the player isnt close enough or if the lever was already used then stop here and do nothing
        if (!playerInRange || activated)
        {
            return;
        }    
            
        // Checks in the interaction button was prerssed this frame
        if (Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            ActivateLever();
        }
    }

    private void ActivateLever()
    {
        // Marks the lever as used
        activated = true;

        // Tells the Animator to play the lever animation
        leverAnimator.SetTrigger("Activate");

        // If this lever has a regular door, then open it
        if (door != null)
        {
            // Tells the connected door to open
            door.OpenDoor();
        }

        // If this lever has a drawbridge lower it
        if (drawbridge != null)
        {
            // Tells the connected door to open
            drawbridge.LowerBridge();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        // Checks if the object that entered the trigger has a CharacterController (Aka the player)
        CharacterController player = other.GetComponentInParent<CharacterController>();
        
        // If a player was found then they are close enough to use the lever
        playerInRange = true;
        
    }


    private void OnTriggerExit(Collider other)
    {
        // Checks if the object leaving the trigger has a CharacterController (Aka the player)
        CharacterController player = other.GetComponentInParent<CharacterController>();

        // If it was the player then they are no longer close enough to use the lever
        playerInRange = false;
    }
}
