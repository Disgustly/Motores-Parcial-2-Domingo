using UnityEngine;

public class MeleeMouse : MonoBehaviour
{
    [SerializeField] private string typeName = "Melee";  // Mice with the same name share stats
    [SerializeField] private Transform pointA;           // This mouse's own patrol points
    [SerializeField] private Transform pointB;
    [SerializeField] private float waitTimeAtEnds = 0.5f;

    [Header("Visual")]
    [SerializeField] private Transform visual;           // The model child
    [Tooltip("Y rotation when the model faces right. Try -90 if it faces the wrong way.")]
    [SerializeField] private float rightFacingYaw = 180f;

    private MeleeMouseStats stats; // Shared (flyweight)
    private int currentLife;       // This mouse only
    private bool movingToB = true;
    private float waitTimer;

    private Quaternion originalRotation; // The model's rotation as imported
    private bool? facingRight;           // Last direction, so we only log changes

    public int CurrentLife => currentLife;

    private void Awake()
    {
        stats = MeleeMouseFactory.Get(typeName);
        currentLife = stats.MaxLife;

        // Use the first child if the visual wasn't assigned
        if (visual == null && transform.childCount > 0)
        {
            visual = transform.GetChild(0);
        }

        if (visual != null)
        {
            originalRotation = visual.localRotation;
        }
    }

    private void Start()
    {
        transform.position = pointA.position;
    }

    private void Update()
    {
        // Pause briefly at each end
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = movingToB ? pointB.position : pointA.position;

        // Face the point we're walking toward
        float directionX = target.x - transform.position.x;
        if (Mathf.Abs(directionX) > 0.01f)
        {
            FaceDirection(directionX > 0f);
        }

        // Speed comes from the shared stats
        transform.position = Vector3.MoveTowards(transform.position, target, stats.Speed * Time.deltaTime);

        // Turn around at each end
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingToB = !movingToB;
            waitTimer = waitTimeAtEnds;
        }
    }

    // Rotates the model so it faces left or right. The scale is left alone.
    private void FaceDirection(bool faceRight)
    {
        if (visual == null) return;

        // Left is the right-facing angle turned by 180 degrees
        float yaw = faceRight ? rightFacingYaw : rightFacingYaw + 180f;
        visual.localRotation = originalRotation * Quaternion.Euler(0f, yaw, 0f);

        if (facingRight != faceRight)
        {
            facingRight = faceRight;
            Debug.Log($"{name} now faces {(faceRight ? "right" : "left")}", this);
        }
    }

    // The attack will call this later
    public void TakeDamage(int amount)
    {
        currentLife -= amount;

        if (currentLife <= 0)
        {
            LevelAudio.PlayEnemyHurt();
            Destroy(gameObject);
        }
        else
        {
            LevelAudio.PlayEnemyDeath();
        }
    }

    // Runs every physics frame while the player touches the mouse.
    // The cooldown in LivesManager decides when a hit actually counts.
    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.TryHitPlayer();
        }
    }

    // Testing only: right-click the MeleeMouse header in the Inspector
    [ContextMenu("Take 1 Damage (Test)")]
    private void TakeTestDamage()
    {
        TakeDamage(1);
    }
}




