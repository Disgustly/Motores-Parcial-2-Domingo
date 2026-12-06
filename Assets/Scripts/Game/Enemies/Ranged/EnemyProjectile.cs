using UnityEngine;

// Moves in a straight line. Hurts the player once, then disappears.
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;          // Set to ONLY the Ground layer
    [SerializeField] private float lifeTime = 3f;            // Destroys itself after this many seconds
    [SerializeField] private bool showDebugLogs = true;      // Turn off once it works

    private Vector3 direction;
    private float speed;

    // Called by RangedMouse right after the shot is created
    public void Launch(Vector3 moveDirection, float moveSpeed)
    {
        direction = moveDirection.normalized;
        speed = moveSpeed;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore enemies, including the mouse that fired this shot
        if (other.GetComponentInParent<RangedMouse>() != null) return;
        if (other.GetComponentInParent<MeleeMouse>() != null) return;
        if (other.GetComponentInParent<EnemyProjectile>() != null) return;

        if (showDebugLogs)
        {
            Debug.Log($"Projectile touched '{other.name}' on layer '{LayerMask.LayerToName(other.gameObject.layer)}'", this);
        }

        // Hit the player: take a life (or be blocked by the invulnerability) and disappear
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            if (LivesManager.Instance != null)
            {
                LivesManager.Instance.TryHitPlayer();
            }

            Destroy(gameObject);
            return;
        }

        // Hit the floor or a platform: disappear
        if (((1 << other.gameObject.layer) & groundLayer.value) != 0)
        {
            Destroy(gameObject);
        }
    }
}


