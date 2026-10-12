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

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.8f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 0.15f;
    public float lookLimit = 85f;

    [Header("Head Bob - Accessibility")]
    public bool useHeadBob = true;

    [Header("Wall Run")]
    public float wallCheckDist = 0.5f;
    public float wallJumpAwayForce = 10f;
    public float wallJumpForce = 10f;
    public float wallJumpHeighMultiplier = 1f;
    [Range(0, 1)] public float wallJumpKeepMomentum = 0.6f;
    public float wallJumpCooldown = 0.2f;
    public bool wallSlideEnabled = true;
    public float wallSlideSpeed = 3f;
    public float wallSpeed = 3f;
    public float fallRate = 8f;

    private bool isWallRunning;
    private Vector3 wallNormal;
    private Vector3 wallRunDirection;
    private Vector3 horizontalVelocity;

    private float wallRunTimer;
    private float wallJumpCooldownTimer;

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

    private bool headBobEnabled;

    // The moving platform the player is currently standing on
    private Transform currentPlatform;

    // Where the platform was during the previous frame
    private Vector3 platformLastPosition;

    // Gives a tiny amount of forgiveness if Unity stops saying we are touching the moving platform
    private float platformContactTimer;

    // How long we still consider the player to be on the platform after the last contact with it
    [SerializeField] private float platformContactGraceTime = 0.15f;

    [Header("Sprint FOV")]
    [SerializeField] private float normalFOV;
    [SerializeField] private float sprintFOV;
    [SerializeField] private float fovChangeSpeed;
 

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
    }


    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();
        toggleHeadBobAction.action.Disable();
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
        Move();
        WallRun();

        HeadBob();
        ToggleHeadBob();

        SprintFOV();

    }

    private void LateUpdate()
    {
        MoveWithPlatform();
    }

    #region --Movememnt--

    private void Input()
    {
        // Read movement input from the Input System
        moveInput = moveAction.action.ReadValue<Vector2>();
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }


    private void Look()
    {
        lookInput = lookAction.action.ReadValue<Vector2>();

        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // Turn the player left/right
        transform.Rotate(Vector3.up * mouseX);

        // Look up/down
        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(cameraPitch, -lookLimit, lookLimit);

        playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void Jump()
    {
        // Only continue if the jump button was pressed
        if (!jumpAction.action.WasPressedThisFrame())
        {
            return;
        }

        // Count as being on a moving platform if we touched one recently
        bool standingOnMovingPlatform = currentPlatform != null && platformContactTimer > 0f;

        // Player can jump if they are on normal ground or standing on a moving platform
        if (controller.isGrounded || standingOnMovingPlatform)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            // Have left the moving platform
            currentPlatform = null;
            platformContactTimer = 0f;

            Debug.Log("NORMAL JUMP FIRED");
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

        //
        Vector3 normalMovement = movement * speed;

        if (horizontalVelocity.magnitude > 0.1f)
        {
            normalMovement += horizontalVelocity;
        }

        // This is the movement we actually want to use
        controller.Move(normalMovement * Time.deltaTime);

        //reduce wall jump direction
        horizontalVelocity = Vector3.Lerp(horizontalVelocity, Vector3.zero, 5f * Time.deltaTime);

        // Gravity
        if (!controller.isGrounded && !isWallRunning)
        {
            verticalVelocity += gravity * Time.deltaTime;

        }

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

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
        // Accessibility option
        if (!headBobEnabled)
        {
            ResetCameraPosition();
            return;
        }

        // Only bob while walking/running on the ground
        if (controller.isGrounded && moveInput.magnitude > 0.1f)
        {
            headBobTimer += Time.deltaTime * headBobSpeed;

            float bobX = Mathf.Sin(headBobTimer) * headBobAmount;

            float bobY = Mathf.Cos(headBobTimer * 2f) * headBobAmount;

            playerCamera.transform.localPosition = cameraStartPosition + new Vector3(bobX, bobY, 0f);
        }
        else
        {
            ResetCameraPosition();
        }
    }


    private void ResetCameraPosition()
    {
        playerCamera.transform.localPosition =
            Vector3.Lerp(playerCamera.transform.localPosition, cameraStartPosition,
                 Time.deltaTime * 10f);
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
        if (!isTouchingWall || controller.isGrounded || wallJumpCooldownTimer > 0f)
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

        isWallRunning = true;

        wallNormal = wallHit.normal;

        // Jump off wall
        if (jumpAction.action.WasPressedThisFrame())
        {
            WallJump();
        }

        // Direction along wall
        wallRunDirection = Vector3.Cross(wallNormal, Vector3.up);

        // Follow player's forward direction
        if (Vector3.Dot(wallRunDirection, transform.forward) < 0f)
        {
            wallRunDirection = -wallRunDirection;
        }

        // Move along wall
        controller.Move(wallRunDirection * wallSpeed * Time.deltaTime);

        // Slow falling
        if (verticalVelocity < 0f)
        {
            verticalVelocity = Mathf.Lerp(verticalVelocity, -wallSlideSpeed, Time.deltaTime * fallRate);
        }

    }

    void WallJump()
    {
        horizontalVelocity = wallNormal * wallJumpAwayForce;

        // push player away
        verticalVelocity = wallJumpForce * wallJumpHeighMultiplier;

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

    private void SprintFOV()
    {
        // Decide which FOV they should be using
        float targetFOV = normalFOV;

        // If the player is sprinting and actually moving use the sprint FOV
        if (sprintAction.action.IsPressed() && moveInput.magnitude > 0.1f)
        {
            targetFOV = sprintFOV;
        }

        // Smoothly move the camera FOV towards the target FOV
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, fovChangeSpeed * Time.deltaTime);
    }
}