
/*
 * BY: CIARAN MCILVANEY
 * Speed Based FOV Script
 *
 * Changes the camera FOV depending on how fast the player is moving. Standing still gives a slightly smaller FOV. Moving faster brings the camera back to the player's chosen FOV.
 */

using UnityEngine;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(Camera))]
public class SpeedBasedFOV : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private CharacterController playerController;

    [Header("Speed FOV Settings")]

    // Able to turn this effect on or off in the Inspector
    [SerializeField] private bool useDynamicFOV = true;

    // How much smaller the FOV is when standing still
    [SerializeField] private float idleFOVReduction = 8f;

    // Player speed needed to reach their full FOV
    [SerializeField] private float speedForFullFOV = 8f;

    // How smoothly the camera changes between FOV values
    [SerializeField] private float transitionTime = 0.3f;

    // Player's camera
    private Camera playerCamera;

    // Remembers the FOV we are currently displaying
    private float currentFOV;

    // Used to make the FOV change smoothly
    private float fovVelocity;

    private void Awake()
    {
        // Gets the camera this script is attached to
        playerCamera = GetComponent<Camera>();
    }

    private void Start()
    {
        // Gets the FOV selected in Isaac's settings menu
        float maximumFOV = GetPlayerFOV();

        // Start with the smaller FOV since the player is not moving
        currentFOV = useDynamicFOV ? Mathf.Max(40f, maximumFOV - idleFOVReduction) : maximumFOV;

        playerCamera.fieldOfView = currentFOV;
    }

    private void LateUpdate()
    {
        // Do not update the effect while the game is paused
        if (Time.timeScale == 0f)
        {
            playerCamera.fieldOfView = currentFOV;
            return;
        }

        // Players chosen FOV from the settings menu
        float maximumFOV = GetPlayerFOV();

        // Find how fast the player is moving horizontally
        // Ignore vertical speed so jumping does not change the FOV
        Vector3 movement = playerController.velocity;
        movement.y = 0f;

        float currentSpeed = movement.magnitude;

        // Converts the players speed into a value between 0 and 1
        // 0 means standing still and 1 means running at full speed
        float speedAmount = Mathf.InverseLerp(0f, Mathf.Max(0.01f, speedForFullFOV), currentSpeed);

        // Figure out the smaller FOV for standing still
        float idleFOV = Mathf.Max(40f, maximumFOV - idleFOVReduction);

        // Find the FOV we want the camera to move towards
        float targetFOV = maximumFOV;

        if (useDynamicFOV)
        {
            targetFOV = Mathf.Lerp(idleFOV, maximumFOV, speedAmount);
        }

        // Smoothly change the FOV instead of instantly snapping
        currentFOV = Mathf.SmoothDamp(currentFOV, targetFOV, ref fovVelocity, Mathf.Max(0.01f, transitionTime));

        // Apply the new FOV to the camera
        playerCamera.fieldOfView = currentFOV;
    }

    private float GetPlayerFOV()
    {
        // Uses the same saved setting as Isaacs FOV slider
        return Mathf.Clamp(PlayerPrefs.GetInt("fieldOfView", 70), 40, 100);
    }
}
