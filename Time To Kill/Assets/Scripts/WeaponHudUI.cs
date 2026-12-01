/*
 * BY: CIARAN MCILVANEY
 * Weapon HUD UI Script
 *
 * Automatically finds the weapon the player is currently using.
 * Updates the weapon name icon and time cost for shooting.
 *
 * Also updates the cooldown bar and flashes when the weapon is ready to shoot again.
 */

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponHUDUI : MonoBehaviour
{
    [Header("Weapon References")]

    // The player GameObject that contains our weapon scripts
    [SerializeField] private Transform playerWeaponRoot;

    // The weapon the player is currently using
    private BaseWeapon equippedWeapon;

    // Stores the weapons found on the player
    private BaseWeapon[] playerWeapons;

    [Header("UI References")]

    // Text showing which weapon is equipped
    [SerializeField] private TMP_Text weaponNameText;

    // Text showing how much time each shot costs
    [SerializeField] private TMP_Text timeCostValue;

    // Image showing the weapon's pixel art
    [SerializeField] private Image weaponIcon;

    // The cyan bar showing when the weapon can shoot again
    [SerializeField] private Image cooldownBarFill;


    [Header("Cooldown Ready Flash Settings")]

    // Colour that flashes when the weapon is ready
    [SerializeField] private Color readyFlashColour = new Color32(168, 246, 243, 255);

    // How long the flash lasts
    [SerializeField] private float readyFlashDuration = 0.2f;

    // Remembers the cooldown bars normal colour
    private Color normalCooldownColour;

    // Keeps track of how much time is left in the flash
    private float readyFlashRemaining;

    // Remembers the previous cooldown progress
    private float previousCooldownProgress = 1f;


    private void Start()
    {
        // Remember the normal colour of the cooldown bar
        if (cooldownBarFill != null)
        {
            normalCooldownColour = cooldownBarFill.color;
        }

        // Find all the weapon scripts attached to the player
        if (playerWeaponRoot != null)
        {
            playerWeapons = playerWeaponRoot.GetComponentsInChildren<BaseWeapon>(true);
        }
        else
        {
            Debug.LogWarning("Player Weapon Root has not been assigned.", this);
        }
    }

    private void Update()
    {
        // Check which weapon the player is currently using
        BaseWeapon currentWeapon = FindEquippedWeapon();

        // Check if the equipped weapon has changed
        if (currentWeapon != equippedWeapon)
        {
            // Remember the newly equipped weapon
            equippedWeapon = currentWeapon;

            // Update the weapon name and icon
            UpdateWeaponDisplay();

            // Reset the cooldown flash for the new weapon
            readyFlashRemaining = 0f;
            previousCooldownProgress = 1f;

            if (cooldownBarFill != null)
            {
                cooldownBarFill.color = normalCooldownColour;
            }
        }

        // Stop if the player does not have a weapon
        if (equippedWeapon == null)
        {
            return;
        }

        // Update how much time the weapon costs to fire
        UpdateTimeCost();

        // Update the weapon cooldown bar
        UpdateCooldownBar();
    }


    // Finds whichever weapon is currently enabled
    private BaseWeapon FindEquippedWeapon()
    {
        // Make sure we have found the player's weapons
        if (playerWeapons == null)
        {
            return null;
        }

        // Go through each weapon on the player
        foreach (BaseWeapon weapon in playerWeapons)
        {
            // Skip any missing weapons
            if (weapon == null)
            {
                continue;
            }

            // Check if the weapon is currently active
            if (weapon.isActiveAndEnabled)
            {
                // This is the weapon the player is using
                return weapon;
            }
        }

        // No active weapon was found
        return null;
    }


    // Updates the weapon name and icon
    private void UpdateWeaponDisplay()
    {
        // Clear the HUD if there is no equipped weapon
        if (equippedWeapon == null)
        {
            if (weaponNameText != null)
            {
                weaponNameText.text = "NO WEAPON";
            }

            if (timeCostValue != null)
            {
                timeCostValue.text = "--";
            }

            if (weaponIcon != null)
            {
                weaponIcon.enabled = false;
            }

            if (cooldownBarFill != null)
            {
                cooldownBarFill.fillAmount = 0f;
            }

            return;
        }

        // Get the HUD information from the equipped weapon
        WeaponHUDData weaponData = equippedWeapon.GetComponent<WeaponHUDData>();

        // Check if the weapon has HUD data assigned
        if (weaponData != null)
        {
            // Update the weapon name
            if (weaponNameText != null)
            {
                weaponNameText.text = weaponData.WeaponName.ToUpperInvariant();
            }

            // Update the weapon icon
            if (weaponIcon != null)
            {
                weaponIcon.sprite = weaponData.WeaponSprite;

                weaponIcon.enabled = weaponData.WeaponSprite != null;

                weaponIcon.preserveAspect = true;
            }
        }
        else
        {
            // Use the weapon script name if no HUD data was found
            if (weaponNameText != null)
            {
                weaponNameText.text = equippedWeapon.GetType().Name.ToUpperInvariant();
            }

            // Hide the icon if none has been assigned
            if (weaponIcon != null)
            {
                weaponIcon.enabled = false;
            }
        }
    }


    // Updates the time cost shown on the HUD
    private void UpdateTimeCost()
    {
        // Make sure the time cost text exists
        if (timeCostValue == null)
        {
            return;
        }

        // Get the time cost from Duygu's BaseWeapon script
        float timeCost = equippedWeapon.TimeUsed;

        // Update the text to show the cost
        timeCostValue.text = "-" + timeCost.ToString("0.0") + "s";
    }


    // Updates the cooldown bar and its ready flash
    private void UpdateCooldownBar()
    {
        // Make sure we have our cooldown bar
        if (cooldownBarFill == null)
        {
            return;
        }

        // Get how close the weapon is to being ready
        float cooldownProgress = equippedWeapon.GetCooldownProgress();

        // Update the cyan bar
        cooldownBarFill.fillAmount = cooldownProgress;


        // Check if the weapon has just finished its cooldown
        if (cooldownProgress >= 1f && previousCooldownProgress < 1f)
        {
            // Start the ready flash
            readyFlashRemaining = readyFlashDuration;
        }


        // If the player fires again, stop the previous flash
        if (cooldownProgress < 1f)
        {
            readyFlashRemaining = 0f;
        }


        // Flash the bar when the weapon is ready
        if (readyFlashRemaining > 0f && readyFlashDuration > 0f)
        {
            // Work out how bright the flash should be
            float flashAmount = readyFlashRemaining / readyFlashDuration;

            // Gradually return from light cyan to normal cyan
            cooldownBarFill.color = Color.Lerp(normalCooldownColour, readyFlashColour, flashAmount);

            // Count down the flash
            readyFlashRemaining -= Time.deltaTime;
        }
        else
        {
            // Keep the normal colour when not flashing
            cooldownBarFill.color = normalCooldownColour;
        }

        // Remember the progress for the next frame
        previousCooldownProgress = cooldownProgress;
    }
}
