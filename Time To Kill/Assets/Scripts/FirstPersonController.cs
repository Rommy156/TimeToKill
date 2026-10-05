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
    public float gravity = -20f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 0.15f;
    public float lookLimit = 85f;

    [Header("Head Bob - Accessibility")]
    public bool useHeadBob = true;
    
    private float headBobSpeed = 10f;
    private float headBobAmount = 0.05f;

    private float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float verticalVelocity;
    private float cameraPitch;

    private Vector3 cameraStartPosition;
    private float headBobTimer;

    private bool headBobEnabled;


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
        Move();
        HeadBob();

        ToggleHeadBob();
    }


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

        cameraPitch = Mathf.Clamp( cameraPitch, -lookLimit,lookLimit);

        playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }




    private void Move()
    {
        float speed = walkSpeed;

        if (sprintAction.action.IsPressed())
        {
            speed = sprintSpeed;
        }

        Vector3 movement =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        controller.Move(
            movement * speed * Time.deltaTime
        );


        // Store jump input for a short time
        if (jumpAction.action.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }


        // Keep player grounded
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }


        // Jump as soon as we are grounded
        if (controller.isGrounded &&
            jumpBufferCounter > 0f)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);

            jumpBufferCounter = 0f;
        }


        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(
            Vector3.up * verticalVelocity * Time.deltaTime
        );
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
        if (controller.isGrounded &&
            moveInput.magnitude > 0.1f)
        {
            headBobTimer += Time.deltaTime * headBobSpeed;

            float bobX =
                Mathf.Sin(headBobTimer) * headBobAmount;

            float bobY =
                Mathf.Cos(headBobTimer * 2f) * headBobAmount;

            playerCamera.transform.localPosition =
                cameraStartPosition +
                new Vector3(bobX, bobY, 0f);
        }
        else
        {
            ResetCameraPosition();
        }
    }


    private void ResetCameraPosition()
    {
        playerCamera.transform.localPosition =
            Vector3.Lerp( playerCamera.transform.localPosition,cameraStartPosition,
                 Time.deltaTime * 10f );
    }
}
