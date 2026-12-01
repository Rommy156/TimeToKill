/*
 * BY: CIARAN MCILVANEY
 * Door Status Light Script
 *
 * Controls the warning light above our locked doors.
 * When the door is locked the indicator will be red and when the player activates the lever it turns green.
 */

using UnityEngine;

public class DoorStatusLight : MonoBehaviour
{
    [Header("Indicator References")]

    // The glowing rectangle above the door
    [SerializeField] private Renderer indicatorLens;

    // The Point Light that makes the wall glow
    [SerializeField] private Light indicatorPointLight;


    [Header("Indicator Materials")]

    // The red material for when the door is locked
    [SerializeField] private Material lockedMaterial;

    // The green material for when the door is unlocked
    [SerializeField] private Material unlockedMaterial;


    [Header("Indicator Colours")]

    // The colour of the light when the door is locked
    [SerializeField] private Color lockedLightColor;

    // The colour of the light when the door is unlocked
    [SerializeField] private Color unlockedLightColor;

    // Keeps track fof whether the door has been unlocked
    private bool isUnlocked = false;

    // Lets other scripts check if out door is unlocked
    public bool IsUnlocked
    {
        get { return isUnlocked; }
    }


    private void Start()
    {
        // Make sure the indicator starts off red
        LockDoor();
    }


    public void LockDoor()
    {
        // Remember that the door is currently locked
        isUnlocked = false;

        // Change the indicator lens to the red material
        if (indicatorLens != null && lockedMaterial != null)
        {
            indicatorLens.sharedMaterial = lockedMaterial;
        }

        // Change the Point Light to red
        if (indicatorPointLight != null)
        {
            indicatorPointLight.color = lockedLightColor;
        }
    }


    public void UnlockDoor()
    {
        // Remember that the door has now been unlocked
        isUnlocked = true;

        // Change the indicator lens to the green material
        if (indicatorLens != null && unlockedMaterial != null)
        {
            indicatorLens.sharedMaterial = unlockedMaterial;
        }

        // Change the Point Light to green
        if (indicatorPointLight != null)
        {
            indicatorPointLight.color = unlockedLightColor;
        }
    }
}
