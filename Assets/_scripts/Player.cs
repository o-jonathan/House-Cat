using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [Min(0)]
    [SerializeField] private float speed = 10;
    [SerializeField] private float rotationSpeed = 10;

    [Min(0)]
    [SerializeField] private float jumpHeight = 2;

    [Min(0)]
    [SerializeField] private float gravity = 9.81f;

    [Min(1)]
    [SerializeField] private float fallMultiplier = 1.5f;

    [Range(0, 1)]
    [SerializeField] private float fallCut = 0.5f;

    [Range(-90, 90)]
    [SerializeField] private float moveTilt = 11.25f;

    [Space(5)]
    [SerializeField] private InputAction moveAction;

    [Space(5)]
    [SerializeField] private InputAction jumpAction;
    private float verticalVelocity = 0;


    [Header("Camera")]
    [SerializeField] private float cameraDistance = 5;
    [SerializeField] private float cameraHeight = 2;
    [SerializeField] private float cameraSensitivity = 0.1f;
    [Range(-90, 0)]
    [SerializeField] private float minPitch;
    [Range(0, 90)]
    [SerializeField] private float maxPitch;

    [Space(5)]
    [SerializeField] private InputAction cameraAction;
    private Vector2 cameraInput;
    private float cameraYaw;
    private float cameraPitch;


    [Header("References")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform playerModel;
    [SerializeField] private Animator animator;


    //* Animation
    private static readonly int verticalHash = Animator.StringToHash("vertical");
    private static readonly int horizontalHash = Animator.StringToHash("horizontal");
    private static readonly int groundedHash = Animator.StringToHash("isGrounded");

    private bool paused = false;
    public void SetPaused(bool state) { paused = state; playerCamera.GetComponent<ThirdPersonCamera>().SetPaused(state); }


    private void OnEnable()
    {
        moveAction.Enable();
        // jumpAction.Enable();
        cameraAction.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        cameraAction.Disable();
    }

    private void Update()
    {
        // cameraInput = cameraAction.ReadValue<Vector2>();

        HandleMovement();
        HandleAnimations();
    }

    private void LateUpdate()
    {
        // HandleCamera();
    }

    private void HandleMovement()
    {
        if (paused) return;

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 inputDirection = new(moveInput.x, 0, moveInput.y);

        inputDirection = Vector3.ClampMagnitude(inputDirection, 1);

        Vector3 cameraF = playerCamera.transform.forward;
        Vector3 cameraR = playerCamera.transform.right;

        cameraF.y = 0;
        cameraR.y = 0;

        cameraF.Normalize();
        cameraR.Normalize();

        Vector3 moveDirection = cameraF * inputDirection.z + cameraR * inputDirection.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1);

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && jumpAction.WasPressedThisFrame())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2 * gravity);
        }

        if (controller.collisionFlags.HasFlag(CollisionFlags.CollidedAbove) || (!controller.isGrounded && verticalVelocity > 0 && jumpAction.WasReleasedThisFrame()))
        {
            verticalVelocity *= fallCut;
        }

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2;

        float currentGravity = gravity;

        if (!controller.isGrounded && verticalVelocity < 0)
        {
            currentGravity = gravity * fallMultiplier;
        }

        verticalVelocity -= currentGravity * Time.deltaTime;

        Vector3 moveH = moveDirection * speed;
        Vector3 moveV = Vector3.up * verticalVelocity;

        controller.Move((moveH + moveV) * Time.deltaTime);
    }

    private void HandleAnimations()
    {
        if (paused) return;

        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        playerModel.localPosition = Vector3.zero;

        float tilt = 0f;

        if (controller.isGrounded && moveInput.sqrMagnitude > 0.01f)
            tilt = 1f;

        Quaternion targetRotation = Quaternion.Euler(moveTilt * tilt, 0f, 0f);

        playerModel.localRotation = Quaternion.Slerp(playerModel.localRotation, targetRotation, rotationSpeed * Time.deltaTime);


        animator.SetFloat(verticalHash, verticalVelocity);
        animator.SetFloat(horizontalHash, moveInput.sqrMagnitude);
        animator.SetBool(groundedHash, controller.isGrounded);
    }
}
