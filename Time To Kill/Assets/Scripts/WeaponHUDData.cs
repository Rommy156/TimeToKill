/*
 * BY: CIARAN MCILVANEY
 * Weapon HUD Data Script
 *
 * Stores the weapon name and icon that should be displayed on the Weapon HUD.
 */

using UnityEngine;

public class WeaponHUDData : MonoBehaviour
{
    [Header("Weapon Display Settings")]

    // The name we want to show on the Weapon HUD
    [SerializeField] private string weaponName;

    // The pixel art icon for this weapon
    [SerializeField] private Sprite weaponSprite;


    // Allows the Weapon HUD to read the name
    public string WeaponName => weaponName;

    // Allows the Weapon HUD to read the icon
    public Sprite WeaponSprite => weaponSprite;
}
