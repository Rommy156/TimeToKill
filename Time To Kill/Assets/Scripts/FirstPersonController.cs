using System.Collections.Specialized;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class FirstPersonController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera playerCamera;
    [SerializeField][ReadOnly] private int fieldOfView;
    [SerializeField] private float fovChangeSpeed;
    private float currentFov;
    [SerializeField][ReadOnly] private float fovTimer = 10f;
    [SerializeField][ReadOnly] private float sprintFovTimer = 0f;

    [Header("Input Actions")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference slideAction;
    [SerializeField] private InputActionReference pauseAction;

    [Header("UI Input Actions")]
    [SerializeField] private InputActionReference uiMoveAction;

    private enum ControlScheme { Keyboard, Gamepad }
    [SerializeField][ReadOnly] private ControlScheme currentControlScheme;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.8f;

    [Header("Momentum")]
    [Range(0, 1)][SerializeField] private float groundMomentumKept = 0.5f;
    [Range(0, 1)][SerializeField] private float airMomentumKept = 0.7f;
    [SerializeField] private float groundStopRate = 20f;
    [SerializeField] private float airControl = 30f;

    [Header("Mouse Look")]
    [ReadOnly][SerializeField] private float mouseSensitivity;
    [SerializeField] private float lookLimit = 85f;
    [ReadOnly][SerializeField] private bool invertMouseX;
    [ReadOnly][SerializeField] private bool invertMouseY;

    [Header("Controller Look")]
    [ReadOnly][SerializeField] private float controllerXSensitivity;
    [ReadOnly][SerializeField] private float controllerYSensitivity;
    [ReadOnly][SerializeField] private bool invertRightStickX;
    [ReadOnly][SerializeField] private bool invertRightStickY;

    [Header("Head Bob - Accessibility")]
    [SerializeField] private bool useHeadBob;

    [Header("Slide")]
    [SerializeField] private float slideSpeedThreshold = 6f;
    [SerializeField] private float addedSlideSpeed = 3f;
    [SerializeField][Range(0, 1)] private float slideSpeedKept = 0.6f;
    [SerializeField] private float keepSlidingSpeedThreshold = 3f;
    [SerializeField] private float slideSteeringPower = 0.5f;
    [SerializeField] private float slideCameraDrop = 0.4f;

    [Header("Wall Run")]
    [SerializeField] private float wallCheckDist = 0.5f;
    [SerializeField] private float wallJumpAwayForce = 10f;
    [SerializeField] private float wallJumpForce = 10f;
    [SerializeField] private float wallJumpHeighMultiplier = 1f;
    [SerializeField][Range(0, 1)] private float wallJumpKeepMomentum = 0.6f;
    [SerializeField] private float wallJumpCooldown = 0.2f;
    [SerializeField] private bool wallSlideEnabled = true;
    [SerializeField] private float wallSlideSpeed = 3f;
    [SerializeField] private float wallSpeed = 3f;
    [SerializeField] private float fallRate = 8f;
    [SerializeField] private float wallStickForce = 2f;
    [SerializeField] private float wallRunCameraTilt = 15f;
    [SerializeField] private float cameraTiltSpeed = 10f;

    private bool isWallRunning;
    private Vector3 wallNormal;
    private Vector3 wallRunDirection;
    private Vector3 horizontalVelocity;

    private float wallRunTimer;
    private float wallJumpCooldownTimer;
    private float wallRunSpeed;
    private float cameraTilt;

    private bool isSliding;
    private bool slideQueued;
    private float cameraSlideOffset;

    private float headBobSpeed = 10f;
    private float headBobAmount = 0.05f;

    private float jumpBufferTime = 0.12f;
    private float jumpBufferCounter;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float verticalVelocity;
    private float cameraPitch;

    private Vector3 cameraStartPosition;
    private float headBobTimer;

    private bool isMenuActive;
    [SerializeField] private GameObject pauseMenu;

    // The moving platform the player is currently standing on
    private Transform currentPlatform;

    // Where the platform was during the previous frame
    private Vector3 platformLastPosition;

    // Gives a tiny amount of forgiveness if Unity stops saying we are touching the moving platform
    private float platformContactTimer;

    // How long we still consider the player to be on the platform after the last contact with it
    [SerializeField] private float platformContactGraceTime = 0.15f;


    private void Start()
    {
        controller = GetComponent<CharacterController>();

        cameraStartPosition = playerCamera.transform.localPosition;

        isMenuActive = false;
        if (pauseMenu == null)
        {
            pauseMenu = GameObject.Find("PauseMenu");
            pauseMenu.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Player Preference handling
        GetPlayerPrefs();
    }

    private void OnEnable()
    {
        // Enable input actions
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();
        pauseAction.action.Enable();

        //if (slideAction != null)
        //{
        //    slideAction.action.Enable();
        //}
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();
        pauseAction.action.Disable();

        //if (slideAction != null)
        //{
        //    slideAction.action.Disable();
        //}
    }

    private void Update()
    {
        // Count down the small moving platform grace timer
        if (platformContactTimer > 0f)
        {
            platformContactTimer -= Time.deltaTime;
        }

        // If they havent touched the platform for a little while they are no longer standing on it
        if (platformContactTimer <= 0f && currentPlatform != null)
        {
            currentPlatform = null;
        }

        Input();
        Look();

        Jump();
        //Slide();
        WallRun();
        Move();
        Menu();

        HeadBob();

        //SprintFOV();
    }

    private void LateUpdate()
    {
        MoveWithPlatform();
    }

    #region --Movement--

    private void Input()
    {
        // Read movement input from the Input System
        moveInput = moveAction.action.ReadValue<Vector2>();
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        // Remember jump presses for a short time so pressing just before landing still jumps
        if (jumpAction.action.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void Look()
    {
        lookInput = lookAction.action.ReadValue<Vector2>();

        // Mouse sensitivity
        if (currentControlScheme == ControlScheme.Keyboard)
        {
            float mouseX = lookInput.x * mouseSensitivity;
            float mouseY = lookInput.y * mouseSensitivity;

            // Inverted look control handling.
            if (invertMouseX) mouseX *= -1;
            if (invertMouseY) mouseY *= -1;

            // Turn the player left/right
            transform.Rotate(Vector3.up * mouseX);

            // Look up/down
            cameraPitch -= mouseY;
        }
        else if (currentControlScheme == ControlScheme.Gamepad)
        {
            float stickX = lookInput.x * controllerXSensitivity;
            float stickY = lookInput.y * controllerYSensitivity;

            // Inverted look control handling.
            if (invertRightStickX) stickX *= -1;
            if (invertRightStickY) stickY *= -1;

            // Turn the player left/right
            transform.Rotate(Vector3.up * stickX);

            // Look up/down
            cameraPitch -= stickY;
        }

        // Controller Sensitivity

        // Steer the slide a little with the mouse
        //if (isSliding)
        //{
        //    horizontalVelocity = Quaternion.Euler(0f, mouseX * slideSteeringPower, 0f) * horizontalVelocity;
        //}

        cameraPitch = Mathf.Clamp(cameraPitch, -lookLimit, lookLimit);

        // Tilt the camera away from the wall while wall running
        float targetTilt = 0f;

        if (isWallRunning)
        {
            targetTilt = -Vector3.Dot(wallNormal, transform.right) * wallRunCameraTilt;
        }

        cameraTilt = Mathf.Lerp(cameraTilt, targetTilt, cameraTiltSpeed * Time.deltaTime);

        playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, cameraTilt);
    }

    private void Jump()
    {
        // Only continue if the jump button was pressed recently
        if (jumpBufferCounter <= 0f)
        {
            return;
        }

        // Player can jump if they are on normal ground or standing on a moving platform
        if (IsGrounded())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            // Use up the buffered jump
            jumpBufferCounter = 0f;

            // Have left the moving platform
            currentPlatform = null;
            platformContactTimer = 0f;

            // Jumping ends the slide but keeps its speed
            if (isSliding)
            {
                StopSliding();
            }

            //Debug.Log("NORMAL JUMP FIRED");
        }

    }

    private void Move()
    {
        float speed = sprintSpeed;

        //if (sprintAction.action.IsPressed())
        //{
        //    speed = sprintSpeed;
        //}

        Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Wall running and sliding control the horizontal speed themselves
        if (!isWallRunning && !isSliding)
        {
            if (IsGrounded())
            {
                GroundMovement(movement, speed);
            }
            else
            {
                AirMovement(movement, speed);
            }
        }

        // Gravity
        if (!IsGrounded() && !isWallRunning)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        if (IsGrounded() && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Push slightly into the wall so we stay attached while wall running
        Vector3 wallStick = Vector3.zero;

        if (isWallRunning)
        {
            wallStick = -wallNormal * wallStickForce;
        }

        // This is the movement we actually want to use
        Vector3 finalMovement = horizontalVelocity + wallStick + Vector3.up * verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);

        // If we ran into something lose the speed we couldn't use (so momentum resets on walls)
        Vector3 actualHorizontal = controller.velocity;
        actualHorizontal.y = 0f;

        if (actualHorizontal.magnitude < horizontalVelocity.magnitude - 0.05f)
        {
            horizontalVelocity = actualHorizontal;
        }
    }

    private bool IsGrounded()
    {
        // Unity often says we aren't grounded on a moving platform, so count a recent platform touch as ground too
        bool standingOnMovingPlatform = currentPlatform != null && platformContactTimer > 0f;

        return controller.isGrounded || standingOnMovingPlatform;
    }

    private void GroundMovement(Vector3 movement, float speed)
    {
        // No input, stop quickly
        if (movement.sqrMagnitude < 0.01f)
        {
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, Vector3.zero, groundStopRate * Time.deltaTime);
            return;
        }

        // Keep any extra speed but slowly lose it back down to walk/sprint speed
        float speedToApply = MomentumSpeed(horizontalVelocity.magnitude, speed * movement.magnitude, groundMomentumKept);

        horizontalVelocity = movement.normalized * speedToApply;
    }

    private void AirMovement(Vector3 movement, float speed)
    {
        float currentSpeed = horizontalVelocity.magnitude;

        // Slowly lose any extra speed while in the air
        if (currentSpeed > speed)
        {
            horizontalVelocity = horizontalVelocity.normalized * MomentumSpeed(currentSpeed, speed, airMomentumKept);
        }

        // No input, keep flying the way we were going
        if (movement.sqrMagnitude < 0.01f)
        {
            return;
        }

        // Steer towards the input direction without gaining extra speed
        float airSpeed = Mathf.Max(horizontalVelocity.magnitude, speed * movement.magnitude);

        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, movement.normalized * airSpeed, airControl * Time.deltaTime);
    }

    private float MomentumSpeed(float currentSpeed, float normalSpeed, float keptPerSecond)
    {
        // Going normal speed or slower, just use normal speed
        if (currentSpeed <= normalSpeed)
        {
            return normalSpeed;
        }

        // Going faster than normal, slowly bleed the extra speed off
        return Mathf.Max(normalSpeed, currentSpeed * Mathf.Pow(keptPerSecond, Time.deltaTime));
    }

    private void HeadBob()
    {
        // Smoothly lower the camera while sliding
        float targetSlideOffset = isSliding ? slideCameraDrop : 0f;

        cameraSlideOffset = Mathf.Lerp(cameraSlideOffset, targetSlideOffset, Time.deltaTime * 10f);

        // Accessibility option
        if (!useHeadBob)
        {
            ResetCameraPosition();
            return;
        }

        // Only bob while walking/running on the ground
        if (IsGrounded() && !isSliding && moveInput.magnitude > 0.1f)
        {
            headBobTimer += Time.deltaTime * headBobSpeed;

            float bobX = Mathf.Sin(headBobTimer) * headBobAmount;

            float bobY = Mathf.Cos(headBobTimer * 2f) * headBobAmount;

            playerCamera.transform.localPosition = CameraBasePosition() + new Vector3(bobX, bobY, 0f);
        }
        else
        {
            ResetCameraPosition();
        }
    }

    private void ResetCameraPosition()
    {
        playerCamera.transform.localPosition =
            Vector3.Lerp(playerCamera.transform.localPosition, CameraBasePosition(),
                 Time.deltaTime * 10f);
    }

    private Vector3 CameraBasePosition()
    {
        // Where the camera sits before head bob (lower while sliding)
        return cameraStartPosition + Vector3.down * cameraSlideOffset;
    }

    private void SprintFOV()
    {
        if (sprintAction.action.WasPressedThisFrame() || sprintAction.action.WasReleasedThisFrame())
        {
            currentFov = playerCamera.fieldOfView;
        }

        // If the player is sprinting and actually moving (or sliding) use the sprint FOV
        if ((sprintAction.action.IsPressed() && moveInput.magnitude > 0.1f) || isSliding)
        {
            fovTimer = 0;
            // Smoothly move the camera FOV towards the target 
            if (sprintFovTimer < fovChangeSpeed)
            {
                playerCamera.fieldOfView = Mathf.Lerp(currentFov, fieldOfView + 20, sprintFovTimer / fovChangeSpeed);
                sprintFovTimer += Time.deltaTime;
            }
            else playerCamera.fieldOfView = fieldOfView + 20;
        }
        else
        {
            sprintFovTimer = 0;
            if (fovTimer < fovChangeSpeed)
            {
                playerCamera.fieldOfView = Mathf.Lerp(currentFov, fieldOfView, fovTimer / fovChangeSpeed);
                fovTimer += Time.deltaTime;
            }
            else playerCamera.fieldOfView = fieldOfView;
        }
    }

    #endregion

    #region --Slide--

    private void Slide()
    {
        if (slideAction != null)
        {
            // Pressing slide in the air will slide as soon as you land
            if (slideAction.action.WasPressedThisFrame())
            {
                slideQueued = true;
            }

            if (slideAction.action.WasReleasedThisFrame())
            {
                slideQueued = false;
            }
        }

        // Start sliding if grounded and going fast enough
        if (slideQueued && !isSliding && IsGrounded())
        {
            slideQueued = false;

            if (horizontalVelocity.magnitude >= slideSpeedThreshold)
            {
                StartSliding();
            }
        }

        if (!isSliding)
        {
            return;
        }

        // Leaving the ground ends the slide
        if (!IsGrounded())
        {
            StopSliding();
            return;
        }

        // Slowly lose speed while sliding
        horizontalVelocity *= Mathf.Pow(slideSpeedKept, Time.deltaTime);

        // Too slow to keep sliding
        if (horizontalVelocity.magnitude < keepSlidingSpeedThreshold)
        {
            StopSliding();
        }
    }

    private void StartSliding()
    {
        isSliding = true;

        float currentSpeed = horizontalVelocity.magnitude;

        // Bonus speed: a flat boost plus more the faster we are already going (maxes out at 40 speed)
        float speedModifier = Mathf.Clamp01(currentSpeed / 40f);
        float boost = addedSlideSpeed + Mathf.Lerp(0f, addedSlideSpeed * 2f, speedModifier);

        horizontalVelocity = horizontalVelocity.normalized * (currentSpeed + boost);
    }

    private void StopSliding()
    {
        isSliding = false;
    }

    #endregion

    #region --WallRun--

    private bool Checkwall(out RaycastHit wallHit)
    {
        // get directions

        Vector3[] directions =
        {
                transform.forward, transform.right, -transform.right
        };

        // if raycast hits a awall with WallRun tag then return true
        foreach (Vector3 direction in directions)
        {
            if (Physics.Raycast(transform.position, direction, out wallHit, wallCheckDist))
            {
                Debug.DrawRay(transform.position, direction * wallCheckDist, Color.red);

                if (wallHit.collider.CompareTag("WallRun"))
                {
                    return true;
                }
            }

        }

        wallHit = default;
        return false;
    }

    private void WallRun()
    {
        if (wallJumpCooldownTimer > 0) { wallJumpCooldownTimer -= Time.deltaTime; }

        RaycastHit wallHit;

        bool isTouchingWall = Checkwall(out wallHit);

        // player cant wall run if there is no wall, grounded or cooling down
        if (!isTouchingWall || IsGrounded() || wallJumpCooldownTimer > 0f)
        {
            isWallRunning = false;
            wallRunTimer = 0f;
            return;
        }

        if (verticalVelocity > 0f)
        {
            isWallRunning = false;
            return;
        }

        // Just started wall running, keep the speed we hit the wall with
        if (!isWallRunning)
        {
            wallRunSpeed = Mathf.Max(horizontalVelocity.magnitude, wallSpeed);
        }

        isWallRunning = true;

        wallNormal = wallHit.normal;

        // Direction along wall
        wallRunDirection = Vector3.Cross(wallNormal, Vector3.up);

        // Follow player's forward direction
        if (Vector3.Dot(wallRunDirection, transform.forward) < 0f)
        {
            wallRunDirection = -wallRunDirection;
        }

        // Jump off wall
        if (jumpBufferCounter > 0f)
        {
            WallJump();
            return;
        }

        // Move along wall at the speed we started with
        horizontalVelocity = wallRunDirection * wallRunSpeed;

        // Slow falling, or stick to the wall if wall slide is turned off
        if (wallSlideEnabled)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity = Mathf.Lerp(verticalVelocity, -wallSlideSpeed, Time.deltaTime * fallRate);
            }
        }
        else
        {
            verticalVelocity = 0f;
        }

    }

    void WallJump()
    {
        // Keep some of the wall run speed and push player away from the wall
        horizontalVelocity = wallRunDirection * wallRunSpeed * wallJumpKeepMomentum + wallNormal * wallJumpAwayForce;

        // Jump upward
        verticalVelocity = wallJumpForce * wallJumpHeighMultiplier;

        // Use up the buffered jump
        jumpBufferCounter = 0f;

        isWallRunning = false;
        wallRunTimer = 0f;
        wallJumpCooldownTimer = wallJumpCooldown;
    }

    #endregion

    #region --MovingPlatform--

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("MovingPlatform"))
        {
            // Only count it as standing on the platform if we are touching the top and not jumping upward
            if (hit.normal.y > 0.5f && verticalVelocity <= 0f)
            {
                platformContactTimer = platformContactGraceTime;

                if (currentPlatform != hit.collider.transform)
                {
                    currentPlatform = hit.collider.transform;
                    platformLastPosition = currentPlatform.position;
                }
            }
        }
    }

    private void MoveWithPlatform()
    {
        if (currentPlatform == null) return;

        // Find out how far the platform moved since the last frame
        Vector3 platformMovement = currentPlatform.position - platformLastPosition;

        // Move the player by the exact same amount as the platform
        if (platformContactTimer > 0f)
        {
            controller.Move(platformMovement);
        }

        // Save where the platform is now for the next frame
        platformLastPosition = currentPlatform.position;

    }

    #endregion

    #region Menu
    private void Menu()
    {
        if (pauseAction.action.WasPressedThisFrame() && !isMenuActive)
        {
            // Disable player input except for menuing.
            lookAction.action.Disable();
            moveAction.action.Disable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Enable UI controls.
            uiMoveAction.action.Enable();

            // Open the pause menu.
            pauseMenu.SetActive(true);
            isMenuActive = true;
        }
        else if ((pauseAction.action.WasPressedThisFrame() && isMenuActive) || pauseMenu.activeSelf == false)
        {
            // Update the player controls based on the player's preferences.
            GetPlayerPrefs();

            // Reenable player input.
            lookAction.action.Enable();
            moveAction.action.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Disable UI controls.
            uiMoveAction.action.Disable();

            // Close the pause menu.
            pauseMenu.SetActive(false);
            isMenuActive = false;
        }
    }
    #endregion

    #region Player Preferences
    public void GetPlayerPrefs()
    {
        // Accessibility
        fieldOfView = PlayerPrefs.GetInt("fieldOfView");
        useHeadBob = PlayerPrefs.GetInt("headbob") == 1;

        // Mouse
        mouseSensitivity = PlayerPrefs.GetInt("mouseSensitivity") * 0.01f;
        invertMouseX = PlayerPrefs.GetInt("invertMouseX") == 1;
        invertMouseY = PlayerPrefs.GetInt("invertMouseY") == 1;

        // Controller
        controllerXSensitivity = PlayerPrefs.GetInt("controllerSensitivityX") * 0.01f;
        controllerYSensitivity = PlayerPrefs.GetInt("controllerSensitivityY") * 0.01f;
        invertRightStickX = PlayerPrefs.GetInt("invertStickAimX") == 1;
        invertRightStickY = PlayerPrefs.GetInt("invertStickAimY") == 1;

        playerCamera.fieldOfView = fieldOfView;
    }
    #endregion

    #region Input Handling
    public void OnInputChange()
    {
        // Get which input is currently used and update accordingly
        switch (playerInput.currentControlScheme)
        {
            case "Keyboard&Mouse":
                currentControlScheme = ControlScheme.Keyboard;
                break;
            case "Gamepad":
                currentControlScheme = ControlScheme.Gamepad;
                break;
            default:
                Debug.Log("No input found", this);
                break;
        }
    }
    #endregion
    // Resets the players movement when respawning at a checkpoint
    public void ResetMovementOnRespawn()
    {
        // Remove any momentum from before the player died
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;

        // Reset wall running
        isWallRunning = false;
        wallRunTimer = 0f;
        wallRunSpeed = 0f;
        wallJumpCooldownTimer = 0f;
        wallNormal = Vector3.zero;
        wallRunDirection = Vector3.zero;

        // Reset sliding
        isSliding = false;
        slideQueued = false;

        // Clear any previously buffered jumps
        jumpBufferCounter = 0f;

        // Remove contact with any previous moving platform 
        currentPlatform = null;
        platformLastPosition = Vector3.zero;
        platformContactTimer = 0f;
    }

    public void ResetViewOnRespawn()
    {
        // Make the player look straight ahead
        cameraPitch = 0f;

        // Remove any camera tilt from wall running
        cameraTilt = 0f;

        // Reset the cameras rotation
        playerCamera.transform.localRotation = Quaternion.identity;
    }
}