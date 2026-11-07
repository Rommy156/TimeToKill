using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;

    [Header("Input Actions")]
    public InputActionReference moveAction;
    public InputActionReference lookAction;
    public InputActionReference jumpAction;
    public InputActionReference sprintAction;
    public InputActionReference toggleHeadBobAction;
    public InputActionReference slideAction;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.8f;

    // Small window after walking off a ledge/platform where jump still works
    public float coyoteTime = 0.1f;

    [Header("Momentum")]
    [Range(0, 1)] public float groundMomentumKept = 0.5f;
    [Range(0, 1)] public float airMomentumKept = 0.7f;
    public float groundStopRate = 20f;
    public float airControl = 30f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 0.15f;
    public float lookLimit = 85f;

    [Header("Head Bob - Accessibility")]
    public bool useHeadBob = true;

    [Header("Slide")]
    public float slideSpeedThreshold = 6f;
    public float addedSlideSpeed = 3f;
    [Range(0, 1)] public float slideSpeedKept = 0.6f;
    public float keepSlidingSpeedThreshold = 3f;
    public float slideSteeringPower = 0.5f;
    public float slideCameraDrop = 0.4f;

    [Header("Wall Run")]
    public float wallCheckDist = 0.5f;
    public float wallJumpAwayForce = 10f;
    public float wallJumpForce = 10f;
    public float wallJumpHeighMultiplier = 1f;
    [Range(0, 1)] public float wallJumpKeepMomentum = 0.6f;
    public float wallJumpCooldown = 0.1f;
    public bool wallSlideEnabled = true;

    // Fastest the player can be falling at the moment they grab a wall (catches them)
    public float wallSlideSpeed = 3f;
    public float wallSpeed = 3f;

    // How long a single wall run can last before the player drops off
    public float maxWallRunTime = 1.5f;

    // Gravity while wall running, as a fraction of normal gravity.
    // Starts light and ramps up to the end value, so the player always drops over time.
    [Range(0, 1)] public float wallGravityStart = 0.15f;
    [Range(0, 1)] public float wallGravityEnd = 1f;

    // Two wall faces closer than this angle on the same collider count as the "same wall"
    public float sameWallAngle = 10f;

    public float wallStickForce = 2f;
    public float wallRunCameraTilt = 15f;
    public float cameraTiltSpeed = 10f;

    private bool isWallRunning;
    private Vector3 wallNormal;
    private Vector3 wallRunDirection;
    private Vector3 horizontalVelocity;

    private float wallRunTimer;
    private float wallJumpCooldownTimer;
    private float wallRunSpeed;
    private float cameraTilt;

    // The wall we are currently running on
    private Collider currentWall;

    // The last wall we ran on / jumped off. Can't be used again until we land or touch a different wall
    private Collider lastWall;
    private Vector3 lastWallNormal;

    private bool isSliding;
    private bool slideQueued;
    private float cameraSlideOffset;

    private float headBobSpeed = 10f;
    private float headBobAmount = 0.05f;

    private float jumpBufferTime = 0.12f;
    private float jumpBufferCounter;
    private float coyoteTimer;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float verticalVelocity;
    private float cameraPitch;

    private Vector3 cameraStartPosition;
    private float headBobTimer;

    private bool headBobEnabled;

    [Header("Sprint FOV")]
    [SerializeField] private float normalFOV;
    [SerializeField] private float sprintFOV;
    [SerializeField] private float fovChangeSpeed;

    [Header("Moving Platforms")]
    // How long we still ride a platform after the last contact with it
    [SerializeField] private float platformContactGraceTime = 0.15f;

    // How much of the platform's speed the player keeps when jumping / walking off it
    [Range(0, 1)] public float platformMomentumKept = 1f;

    // How quickly the measured platform speed reacts to changes
    public float platformVelocitySmoothing = 15f;

    // The moving platform the player is currently standing on
    private Transform currentPlatform;

    // Where the platform was the last time we followed it
    private Vector3 platformLastPosition;

    // How far the platform has moved this frame (used to work out its speed)
    private Vector3 platformFrameMovement;

    // Smoothed speed of the platform, given to the player when they leave it
    private Vector3 platformVelocity;

    private float platformContactTimer;


    private void Start()
    {
        controller = GetComponent<CharacterController>();

        cameraStartPosition = playerCamera.transform.localPosition;

        headBobEnabled = useHeadBob;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    private void OnEnable()
    {
        // Enable input actions
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();
        toggleHeadBobAction.action.Enable();

        if (slideAction != null)
        {
            slideAction.action.Enable();
        }
    }


    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();
        toggleHeadBobAction.action.Disable();

        if (slideAction != null)
        {
            slideAction.action.Disable();
        }
    }


    private void Update()
    {
        // Catch up with anything the platform did since last frame BEFORE we move,
        // so our own movement never starts from inside the platform
        FollowPlatform();

        UpdateGroundTimers();

        Input();
        Look();

        Jump();
        Slide();
        WallRun();
        Move();

        HeadBob();
        ToggleHeadBob();

        SprintFOV();
    }

    private void LateUpdate()
    {
        FollowPlatform();
        UpdatePlatformVelocity();
    }

    #region --Movememnt--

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


    private void UpdateGroundTimers()
    {
        // Coyote time: jump still works for a moment after leaving the ground
        if (IsGrounded())
        {
            coyoteTimer = coyoteTime;
        }
        else if (coyoteTimer > 0f)
        {
            coyoteTimer -= Time.deltaTime;
        }

        // Haven't touched the platform for a little while, so we're no longer on it
        if (currentPlatform != null)
        {
            platformContactTimer -= Time.deltaTime;

            if (platformContactTimer <= 0f)
            {
                // Only keep the platform's speed if we actually went into the air
                LeavePlatform(!controller.isGrounded);
            }
        }
    }


    private void Look()
    {
        lookInput = lookAction.action.ReadValue<Vector2>();

        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // Turn the player left/right
        transform.Rotate(Vector3.up * mouseX);

        // Steer the slide a little with the mouse
        if (isSliding)
        {
            horizontalVelocity = Quaternion.Euler(0f, mouseX * slideSteeringPower, 0f) * horizontalVelocity;
        }

        // Look up/down
        cameraPitch -= mouseY;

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

        // Must be on the ground (or have only just left it)
        if (!IsGrounded() && coyoteTimer <= 0f)
        {
            return;
        }

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // Use up the buffered jump and the coyote time
        jumpBufferCounter = 0f;
        coyoteTimer = 0f;

        // Leave the moving platform and keep its speed, so it can't catch up with us
        LeavePlatform(true);

        // Jumping ends the slide but keeps its speed
        if (isSliding)
        {
            StopSliding();
        }
    }


    private void Move()
    {
        float speed = walkSpeed;

        if (sprintAction.action.IsPressed())
        {
            speed = sprintSpeed;
        }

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

        // Gravity (wall running handles its own gravity)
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
        // Moving upward (just jumped / wall jumped) never counts as grounded,
        // even if the controller touched the ground on the previous frame
        return controller.isGrounded && verticalVelocity <= 0f;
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

    private void ToggleHeadBob()
    {
        if (toggleHeadBobAction.action.WasPressedThisFrame())
        {
            headBobEnabled = !headBobEnabled;

            if (!headBobEnabled)
            {
                headBobTimer = 0f;
            }
        }
    }


    private void HeadBob()
    {
        // Smoothly lower the camera while sliding
        float targetSlideOffset = isSliding ? slideCameraDrop : 0f;

        cameraSlideOffset = Mathf.Lerp(cameraSlideOffset, targetSlideOffset, Time.deltaTime * 10f);

        // Accessibility option
        if (!headBobEnabled)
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
        // Decide which FOV they should be using
        float targetFOV = normalFOV;

        // If the player is sprinting and actually moving (or sliding) use the sprint FOV
        if ((sprintAction.action.IsPressed() && moveInput.magnitude > 0.1f) || isSliding)
        {
            targetFOV = sprintFOV;
        }

        // Smoothly move the camera FOV towards the target FOV
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, fovChangeSpeed * Time.deltaTime);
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

        // Bonus speed: a flat boost plus more the faster we are already going (maxes out at 20 speed)
        float speedModifier = Mathf.Clamp01(currentSpeed / 20f);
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

        // Return the first WallRun wall we hit that isn't the wall we just used
        foreach (Vector3 direction in directions)
        {
            if (Physics.Raycast(transform.position, direction, out wallHit, wallCheckDist))
            {
                Debug.DrawRay(transform.position, direction * wallCheckDist, Color.red);

                if (wallHit.collider.CompareTag("WallRun") && !IsBlockedWall(wallHit))
                {
                    return true;
                }
            }
        }

        wallHit = default;
        return false;
    }

    private bool IsBlockedWall(RaycastHit wallHit)
    {
        if (lastWall == null || wallHit.collider != lastWall)
        {
            return false;
        }

        // Same collider, but a different face (e.g. the other side of a pillar) is allowed
        return Vector3.Angle(wallHit.normal, lastWallNormal) < sameWallAngle;
    }

    private void WallRun()
    {
        if (wallJumpCooldownTimer > 0f) { wallJumpCooldownTimer -= Time.deltaTime; }

        // Landing lets the player use every wall again
        if (IsGrounded())
        {
            StopWallRun(false);
            lastWall = null;
            return;
        }

        // No usable wall or still cooling down from a wall jump
        if (wallJumpCooldownTimer > 0f || !Checkwall(out RaycastHit wallHit))
        {
            StopWallRun(true);
            return;
        }

        if (!isWallRunning)
        {
            // Only grab a wall at the top of a jump or while falling
            if (verticalVelocity > 0f)
            {
                return;
            }

            StartWallRun(wallHit);
        }

        currentWall = wallHit.collider;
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

        // Wall runs only last so long, then the player drops off
        wallRunTimer += Time.deltaTime;

        if (wallRunTimer >= maxWallRunTime)
        {
            StopWallRun(true);
            return;
        }

        // Move along wall at the speed we started with
        horizontalVelocity = wallRunDirection * wallRunSpeed;

        if (wallSlideEnabled)
        {
            // Gravity starts light and gets stronger the longer we're on the wall,
            // so the player always slides down no matter how they hit the wall
            float wallRunProgress = wallRunTimer / maxWallRunTime;
            float gravityScale = Mathf.Lerp(wallGravityStart, wallGravityEnd, wallRunProgress);

            verticalVelocity += gravity * gravityScale * Time.deltaTime;
        }
        else
        {
            // Stick to the wall (still limited by maxWallRunTime)
            verticalVelocity = 0f;
        }
    }

    private void StartWallRun(RaycastHit wallHit)
    {
        isWallRunning = true;
        wallRunTimer = 0f;
        currentWall = wallHit.collider;

        // Keep the speed we hit the wall with
        wallRunSpeed = Mathf.Max(horizontalVelocity.magnitude, wallSpeed);

        // Catch the player if they were falling fast
        verticalVelocity = Mathf.Max(verticalVelocity, -wallSlideSpeed);
    }

    private void StopWallRun(bool rememberWall)
    {
        // Remember this wall so it can't be used again straight away
        if (isWallRunning && rememberWall && currentWall != null)
        {
            lastWall = currentWall;
            lastWallNormal = wallNormal;
        }

        isWallRunning = false;
        wallRunTimer = 0f;
        currentWall = null;
    }

    void WallJump()
    {
        // Keep some of the wall run speed and push player away from the wall
        horizontalVelocity = wallRunDirection * wallRunSpeed * wallJumpKeepMomentum + wallNormal * wallJumpAwayForce;

        // Jump upward
        verticalVelocity = wallJumpForce * wallJumpHeighMultiplier;

        // Use up the buffered jump
        jumpBufferCounter = 0f;
        coyoteTimer = 0f;

        // Can't jump back onto this same wall
        StopWallRun(true);
        wallJumpCooldownTimer = wallJumpCooldown;
    }

    #endregion

    #region --MovingPlatform--

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Only care about things under our feet, and not while moving upward
        if (hit.normal.y <= 0.5f || verticalVelocity > 0f)
        {
            return;
        }

        if (hit.collider.CompareTag("MovingPlatform"))
        {
            platformContactTimer = platformContactGraceTime;

            if (currentPlatform != hit.collider.transform)
            {
                currentPlatform = hit.collider.transform;
                platformLastPosition = currentPlatform.position;
                platformFrameMovement = Vector3.zero;
                platformVelocity = Vector3.zero;
            }
        }
        else if (currentPlatform != null)
        {
            // Stepped off onto normal ground, don't get shoved by the platform's speed
            LeavePlatform(false);
        }
    }

    private void FollowPlatform()
    {
        if (currentPlatform == null) return;

        // How far the platform moved since we last followed it
        Vector3 platformMovement = currentPlatform.position - platformLastPosition;
        platformLastPosition = currentPlatform.position;

        if (platformMovement.sqrMagnitude < 0.0000001f) return;

        // Move the player by exactly the same amount. This is done directly instead of with
        // controller.Move so the player can't collide with / clip into the platform they're riding,
        // and so it doesn't reset controller.isGrounded
        transform.position += platformMovement;
        Physics.SyncTransforms();

        platformFrameMovement += platformMovement;
    }

    private void UpdatePlatformVelocity()
    {
        if (currentPlatform == null || Time.deltaTime <= 0f) return;

        // Work out how fast the platform is going (smoothed, so platforms moved in FixedUpdate still read correctly)
        Vector3 frameVelocity = platformFrameMovement / Time.deltaTime;
        float blend = 1f - Mathf.Exp(-platformVelocitySmoothing * Time.deltaTime);

        platformVelocity = Vector3.Lerp(platformVelocity, frameVelocity, blend);
        platformFrameMovement = Vector3.zero;
    }

    private void LeavePlatform(bool keepPlatformMomentum)
    {
        if (currentPlatform == null) return;

        if (keepPlatformMomentum)
        {
            Vector3 inherited = platformVelocity * platformMomentumKept;

            // Carry on moving sideways with the platform
            horizontalVelocity += new Vector3(inherited.x, 0f, inherited.z);

            // Only add upward speed: jumping off a platform going down shouldn't make the jump weaker
            if (inherited.y > 0f)
            {
                verticalVelocity += inherited.y;
            }
        }

        currentPlatform = null;
        platformContactTimer = 0f;
        platformFrameMovement = Vector3.zero;
        platformVelocity = Vector3.zero;
    }

    #endregion
}