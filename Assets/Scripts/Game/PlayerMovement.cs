using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private VirtualJoystick joystick; // The joystick ring in the HUD
    [SerializeField] private Transform groundCheck;    // Empty object at the player's feet
    [SerializeField] private LayerMask groundLayer;    // The layer used by floors and platforms

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float groundCheckRadius = 0.2f;

    // How far the knob must be pushed out (0 to 1) before it counts
    [SerializeField] private float jumpThreshold = 0.6f;

    // Ignores tiny left/right nudges so the player doesn't drift
    [SerializeField] private float sideDeadzone = 0.2f;

    // Jump zone: the knob must point within 60° of straight up (10 to 2 o'clock).
    // This covers up, up-left and up-right.
    private const float JumpZoneCos = 0.5f;

    private Rigidbody rb;
    private bool jumpWasHeld; // True while the knob stays in the jump zone

                              // 1 = last walked right, -1 = last walked left. The attack uses this.
    public float FacingX { get; private set; } = 1f;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 input = joystick.Direction;

        // The knob is in the jump zone when it's pushed far enough and points mostly upward
        bool inJumpZone = input.magnitude > jumpThreshold && input.y >= input.magnitude * JumpZoneCos;

        // True if the player is standing on something in the Ground layer
        bool grounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        // Jump once when the knob enters the zone. Holding it there won't jump again.
        if (inJumpZone && !jumpWasHeld && grounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0f);
        }
        jumpWasHeld = inJumpZone;

        // Left and right work everywhere, including the diagonals.
        // Pushing up-left or up-right jumps and steers at the same time.
        float moveX = Mathf.Abs(input.x) > sideDeadzone ? input.x : 0f;

        if (moveX != 0f) FacingX = Mathf.Sign(moveX);

        // Keep the current vertical speed so gravity and jumps keep working.
        // Z is always 0, so the player stays on the 2D plane.
        rb.linearVelocity = new Vector3(moveX * moveSpeed, rb.linearVelocity.y, 0f);
    }

    // Shows the ground check in the Scene view when the Player is selected
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}



