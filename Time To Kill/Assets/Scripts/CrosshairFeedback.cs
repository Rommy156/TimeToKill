/*
 * BY: CIARAN MCILVANEY
 * Crosshair Feedback Script
 *
 * Changes the crosshair when the player is aiming at an enemy.
 * Flashes white when an enemy is hit.
 * Flashes red and grows slightly when an enemy is killed.
 */

using UnityEngine;
using UnityEngine.UI;

public class CrosshairFeedback : MonoBehaviour
{
    [Header("References")]

    // The players camera
    [SerializeField] private Camera playerCamera;

    // The crosshair image on Canvas
    [SerializeField] private Image crosshairImage;


    [Header("Crosshair Sprites")]

    // Normal crosshair when not looking at an enemy
    [SerializeField] private Sprite normalCrosshair;

    // Crosshair with a dot when looking at an enemy
    [SerializeField] private Sprite enemyHoverCrosshair;


    [Header("Target Detection")]

    // How far the player can aim at an enemy
    [SerializeField] private float detectionRange;

    // Which layers the raycast can hit
    [SerializeField] private LayerMask detectionLayers;


    [Header("Hit Feedback Settings")]

    // White flash when hitting an enemy
    [SerializeField] private Color hitColour;

    // Red flash when killing an enemy
    [SerializeField] private Color killColour;

    // How long the flashes should last
    [SerializeField] private float hitFlashDuration;
    [SerializeField] private float killFlashDuration;

    // How much bigger the crosshair gets when killing an enemy
    [SerializeField] private float killFlashScale;

    // How much of the flash stays at full colour before fading
    [Range(0f, 0.95f)]
    [SerializeField] private float flashHoldPercentage;


    // Remembers the normal appearance of the crosshair
    private Color normalColour;
    private Vector3 normalScale;

    // Remembers the colour and size of the current flash
    private Color currentFlashColour;
    private float currentFlashScale = 1f;

    // Used to keep track of the flash timing
    private float flashDuration;
    private float flashTimeRemaining;

    // Remembers if a kill flash is currently playing
    private bool killFlashActive;

    private void Awake()
    {
        normalColour = crosshairImage.color;
        normalScale = crosshairImage.rectTransform.localScale;

    }

    private void Update()
    {
        // Make sure our camera and crosshair are assigned
        if (playerCamera == null || crosshairImage == null)
        {
            return;
        }

        // Start by assuming we are not aiming at an enemy
        bool aimingAtEnemy = false;

        // Create a ray going straight forward from the camera
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        // Check what the player is looking at
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, detectionLayers, QueryTriggerInteraction.Ignore))
        {
            // Check if we are looking at an enemy
            if (hit.collider.CompareTag("Enemy") && hit.collider.GetComponent<EnemyEvents>() != null)
            {
                aimingAtEnemy = true;
            }
        }

        // Choose which crosshair sprite should be displayed
        Sprite selectedCrosshair = aimingAtEnemy ? enemyHoverCrosshair : normalCrosshair;

        // Only change the sprite if it needs to change
        if (crosshairImage.sprite != selectedCrosshair)
        {
            crosshairImage.sprite = selectedCrosshair;
        }
    }

    private void LateUpdate()
    {
        // Make sure our crosshair exists
        if (crosshairImage == null)
        {
            return;
        }

        // Check if we are currently playing a flash
        if (flashTimeRemaining > 0f)
        {
            // Find how much time has passed since the flash started
            float timePassed = flashDuration - flashTimeRemaining;

            // Work out how long the colour should stay fully visible
            float holdDuration = flashDuration * flashHoldPercentage;

            // Start at full flash strength
            float flashStrength = 1f;

            // After holding the colour, gradually fade back to normal
            if (timePassed > holdDuration)
            {
                // How much time we have for the fade
                float fadeDuration = flashDuration - holdDuration;

                // Work out how far through the fade we are
                float fadeProgress = (timePassed - holdDuration) / Mathf.Max(0.01f, fadeDuration);

                // Gradually reduce the flash strength
                flashStrength = 1f - Mathf.Clamp01(fadeProgress);
            }

            // Change the crosshair colour based on the flash
            crosshairImage.color = Color.Lerp(normalColour, currentFlashColour, flashStrength);

            // Make the crosshair bigger during a kill flash
            float scaleAmount = Mathf.Lerp(1f, currentFlashScale, flashStrength);

            crosshairImage.rectTransform.localScale = normalScale * scaleAmount;

            // Count down the flash
            flashTimeRemaining -= Time.deltaTime;
        }
        else
        {
            // Return everything to normal when the flash ends
            crosshairImage.color = normalColour;
            crosshairImage.rectTransform.localScale = normalScale;

            // We are no longer playing a kill flash
            killFlashActive = false;
        }
    }

    // Called whenever the player hits an enemy
    public void ShowHitFlash(int damage)
    {
        // Do not interrupt a kill flash with a normal hit flash
        if (killFlashActive && flashTimeRemaining > 0f)
        {
            return;
        }

        // Start our white hit flash
        StartFlash(hitColour, hitFlashDuration, 1f, false);
    }

    // Called whenever an enemy is killed
    public void ShowKillFlash()
    {
        // Start our red kill flash
        StartFlash(killColour, killFlashDuration, killFlashScale, true);
    }

    // Starts either a hit or kill flash
    private void StartFlash(Color flashColour, float duration,float scale, bool isKill)
    {
        // Remember the colour we want to flash
        currentFlashColour = flashColour;

        // Remember how big the crosshair should get
        currentFlashScale = scale;

        // Start the flash timer
        flashDuration = Mathf.Max(0.01f, duration);
        flashTimeRemaining = flashDuration;

        // Remember whether this is a kill flash
        killFlashActive = isKill;
    }

    private void OnDisable()
    {
        // Return the crosshair to normal if the script is disabled
        if (crosshairImage != null)
        {
            crosshairImage.color = normalColour;
            crosshairImage.rectTransform.localScale = normalScale;
        }
    }
}
