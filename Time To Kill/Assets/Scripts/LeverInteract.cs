/*
 * BY: CIARAN MCILVANEY
 * Lever Interaction
 * 
 * Checks if the player is close enough to the lever. When the interaction button is pressed then the leber animation plays once and tells its door to open
 */

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Recongize PlayStation controllers
using UnityEngine.InputSystem.DualShock;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class LeverInteract : MonoBehaviour
{
    // The Animator that controls the lever animation
    [SerializeField] private Animator leverAnimator;

    // The door that this lever will open
    [SerializeField] private DoorController door;

    // The warning light above the door
    [SerializeField] private DoorStatusLight doorStatusLight;

    // The popup that appears when the player unlocks the door
    [SerializeField] private AccessGrantedUI accessGrantedUI;

    // The drawbridge this lever can lower
    [SerializeField] private DrawbridgeController drawbridge;

    // The button used to activate the lever
    // This lets both keyboard and controller players interact
    [SerializeField] private InputActionReference interactionAction;

    // UI popup telling the player what button to press
    [SerializeField] private GameObject leverInteractionPrompt;

    // The text inside lever popup this will change depending on whether the player is using a keyboard or a controller
    [SerializeField] private TextMeshProUGUI leverPromptText;

    // Remembers if the player is using a controller
    private bool usingController = false;

    // Keeps track of if the player is standing close enough to the lever
    private bool playerInRange = false;

    // Keeps tracks of if the lever has already been used
    private bool activated = false;

    private void Start()
    {
        // Show the keyboard button for now (Will be changed later in development)
        SetInteractionButton("E");
    }
    
    private void OnEnable()
    {
        // This allows to detect when the player presses the button
        if (!interactionAction.action.enabled)
        {
            interactionAction.action.Enable();
        }
    }
    private void Update()
    {
        // If the player isnt close enough or if the lever was already used then stop here and do nothing
        if (!playerInRange || activated)
        {
            return;
            
        }    
            
        // Checks in the interaction button was prerssed this frame
        if (interactionAction != null && interactionAction.action != null && interactionAction.action.WasPressedThisFrame())
        {
            ActivateLever();
        }
    }

    private void ActivateLever()
    {
        // Marks the lever as used
        activated = true;

        // Hide the interaction popup since the lever has been used
        leverInteractionPrompt.SetActive(false);

        // Tells the Animator to play the lever animation
        leverAnimator.SetTrigger("Activate");

        // If this lever has a regular door, then open it
        if (door != null)
        {
            // Tells the connected door to open
            door.OpenDoor();

            // If this door has a warning light change it green
            if (doorStatusLight != null)
            {
                // Tells our DoorStatusLight script that the door is unlocked and changes both the material and the Point Light colour
                doorStatusLight.UnlockDoor();
            }

            if (accessGrantedUI != null)
            {
                // Tell our UI script to play its popup animation
                accessGrantedUI.ShowPopup();
            }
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
        if (other.gameObject.tag == "Player")
        {
            // If a player was found then they are close enough to use the lever
            playerInRange = true;

            // If the lever has not been used then show the popup
            if (!activated)
            {
                leverInteractionPrompt.SetActive(true);
            }
        }
   
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // If it was the player then they are no longer close enough to use the lever
            playerInRange = false;

            // Hide the interaction popup since the player walked away
            leverInteractionPrompt.SetActive(false);
            
        }
 
    }

    public void SetInteractionButton(string buttonName)
    {
        // Change the button shopwn in the interaction popup
        // FOR ISSAC (My idea is to have the actual button name coming from a different script whioch detects the player controller (PS5 △) (Xbox Y)

        leverPromptText.text = "[" + buttonName + "] PULL LEVER";
    }
}
