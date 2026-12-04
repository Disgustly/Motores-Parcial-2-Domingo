using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private VirtualJoystick joystick; // The joystick ring in the HUD
    [SerializeField] private Transform groundCheck;    // Empty object at the player's feet
    [SerializeField] private LayerMask groundLayer;    // The layer used by floors and platforms

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float groundCheckRadius = 0.15f;

    // How far the ball must be pushed out (0 to 1) before it counts as a jump
    [SerializeField] private float jumpThreshold = 0.6f;

    // Ignores tiny left/right movements so the player doesn't drift
    [SerializeField] private float sideDeadzone = 0.2f;

    // 0.5 = the ball must be within 60° of straight up (10 to 2 o'clock)
    private const float JumpZoneCos = 0.5f;

    private Rigidbody rb;             // 3D Rigidbody
    private bool jumpWasHeld;         // True while the ball stays in the jump zone

    private void Awake()
    {
        // This script and the Rigidbody must be on the same object
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 input = joystick.Direction;

        // The ball is in the jump zone when it's pushed far enough out
        // and pointing mostly upward (between 10 and 2 o'clock)
        bool jumpHeld = input.magnitude > jumpThreshold && input.y >= input.magnitude * JumpZoneCos;

        // True if any ground collider overlaps the sphere at the player's feet
        bool grounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        // Jump once when the ball enters the zone. Holding it there won't jump again.
        if (jumpHeld && !jumpWasHeld && grounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0f);
        }
        jumpWasHeld = jumpHeld;

        // Outside the jump zone, move left or right with the ball
        float moveX = 0f;
        if (!jumpHeld && Mathf.Abs(input.x) > sideDeadzone)
        {
            moveX = input.x;
        }

        // Keep the current vertical speed so gravity and jumps keep working.
        // Z is always 0, so the player stays on the 2D plane.
        rb.linearVelocity = new Vector3(moveX * moveSpeed, rb.linearVelocity.y, 0f);
    }
}


