using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    private float sides;
    private float forword;

    private Vector3 move;
    private float speed = 12f;

    private float gravity = -9.81f * 2f;
    private float jumpHeight = 3f;

    [SerializeField] private Transform groundCheck;
    private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private Vector3 velocity;
    private bool isGrounded;

    // Jump helpers so presses are never lost
    private float jumpBufferTime = 0.15f;  // remember a press slightly before landing
    private float coyoteTime = 0.1f;       // allow a jump just after walking off an edge
    private float jumpBufferCounter;
    private float coyoteCounter;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        // Subscribe in Start so InputController.Awake has already run
        if (InputController.Instance != null)
        {
            InputController.Instance.OnJumpPressed += HandleJump;
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.OnJumpPressed -= HandleJump;
        }
    }

    // Event handler: called by InputController when Jump is pressed
    private void HandleJump()
    {
        jumpBufferCounter = jumpBufferTime;
    }

    private void Update()
    {
        // Ground check (falls back to CharacterController if groundCheck isn't assigned)
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask) || controller.isGrounded;
        }
        else
        {
            isGrounded = controller.isGrounded;
        }

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        // Movement
        sides = 0f;
        forword = 0f;

        if (InputController.Instance.IsForwardPressed()) forword += 1f;
        if (InputController.Instance.IsBackwardPressed()) forword -= 1f;
        if (InputController.Instance.IsLeftPressed()) sides -= 1f;
        if (InputController.Instance.IsRightPressed()) sides += 1f;

        move = transform.right * sides + transform.forward * forword;
        move.y = 0f;
        move = Vector3.ClampMagnitude(move, 1f);

        // Jump
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
        jumpBufferCounter -= Time.deltaTime;

        // Gravity
        velocity.y += gravity * Time.deltaTime;

        controller.Move((move * speed + velocity) * Time.deltaTime);
    }
}
