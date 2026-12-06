using UnityEngine;

// A stationary mouse that shoots at the player while the player is inside its Range box
public class RangedMouse : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private string typeName = "Melee"; // Same type as the melee mice, so the same health

    [Header("Range")]
    [Tooltip("A box collider (child object) that marks where the mouse can see the player.")]
    [SerializeField] private Collider range;

    [Header("Shooting")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;        // Optional: where shots appear. Empty = this object's position.
    [SerializeField] private float fireInterval = 4f;    // Seconds between shots
    [SerializeField] private float projectileSpeed = 6f; // Speed of each projectile. Change it here.

    private MeleeMouseStats stats; // Shared health (flyweight)
    private int currentLife;       // This mouse only
    private float fireTimer;
    private Collider playerCollider;
    public Collider RangeCollider => range;


    private void Awake()
    {
        stats = MeleeMouseFactory.Get(typeName);
        currentLife = stats.MaxLife;

        // The Range must be a trigger so it doesn't push the player away
        if (range != null)
        {
            range.isTrigger = true;
        }

        fireTimer = fireInterval; // The first shot comes after one interval
    }

    private void Start()
    {
        // Find the player once, so we know which collider to check
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();

        if (player != null)
        {
            playerCollider = player.GetComponentInChildren<Collider>();
        }
        else
        {
            Debug.LogWarning($"{name}: no PlayerMovement found in this scene.", this);
        }
    }

    private void Update()
    {
        // The timer keeps running even when the player is outside the Range.
        // Once it reaches 0 it stays there, so the mouse shoots right away when the player enters.
        fireTimer -= Time.deltaTime;
        if (fireTimer < 0f) fireTimer = 0f;

        // Only shoot while the player is inside the Range
        if (!PlayerInRange()) return;

        if (fireTimer > 0f) return;

        fireTimer = fireInterval;
        Shoot();
    }

    // True if any part of the player's collider touches the Range box
    private bool PlayerInRange()
    {
        if (range == null || playerCollider == null) return false;

        return range.bounds.Intersects(playerCollider.bounds);
    }

    private void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"{name}: no Projectile Prefab assigned.", this);
            return;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;

        // Aim from the shot position toward the center of the player.
        // Z is set to 0 so the shot stays on the 2D plane.
        Vector3 aim = playerCollider.bounds.center - spawnPosition;
        aim.z = 0f;

        if (aim.sqrMagnitude < 0.0001f)
        {
            aim = Vector3.left; // Safety fallback if the player is exactly on the spawn point
        }

        EnemyProjectile shot = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        shot.Launch(aim, projectileSpeed);
    }

    // Same as the melee mice. The attack will call this later.
    public void TakeDamage(int amount)
    {
        currentLife -= amount;

        if (currentLife <= 0)
        {
            Destroy(gameObject);
        }
    }

    // Testing only: right-click the RangedMouse header in the Inspector
    [ContextMenu("Take 1 Damage (Test)")]
    private void TakeTestDamage()
    {
        TakeDamage(1);
    }
}

