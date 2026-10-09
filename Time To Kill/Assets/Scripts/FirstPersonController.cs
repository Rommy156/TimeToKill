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

    private Transform currentPlatform;
    private Vector3 platformLastPosition;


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
        Input();
        Look();

        Jump();
        Move();
        WallRun();

        HeadBob();
        ToggleHeadBob();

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
        // jump
        if (!jumpAction.action.WasPressedThisFrame()) return;

        if (!controller.isGrounded )
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            currentPlatform = null;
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

        controller.Move( movement * speed * Time.deltaTime );

        //reduce wall jump direction
        horizontalVelocity = Vector3.Lerp (horizontalVelocity, Vector3.zero, 5f * Time.deltaTime);

        // Gravity
        if (!controller.isGrounded && !isWallRunning)
        {
            verticalVelocity += gravity * Time.deltaTime;

        }
        if (controller.isGrounded && verticalVelocity < 0f)
        { verticalVelocity = -2f; }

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
        if (wallJumpCooldownTimer >  0) {wallJumpCooldownTimer -= Time.deltaTime;}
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
            if (hit.normal.y > 0.5f)
            {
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

        // only carry when player is on platform
        if (!controller.isGrounded) return;

        Vector3 platformMovement = currentPlatform.position - platformLastPosition;

        controller.Move(platformMovement);

        platformLastPosition = currentPlatform.position;

    }
    #endregion

}


