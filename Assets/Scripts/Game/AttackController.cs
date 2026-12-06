using System.Collections.Generic;
using UnityEngine;

// Put this on the AttackButton. The button's On Click calls Attack().
public class AttackController : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 2;        // Half of the Melee health (3), rounded up
    [SerializeField] private float cooldown = 0.5f; // Seconds between attacks

    [Header("Attack Box")]
    [SerializeField] private Vector2 boxSize = new Vector2(1.5f, 1.5f); // Width and height of the box
    [SerializeField] private float boxDistance = 1f;                    // How far in front of the player it appears

    private PlayerMovement player;
    private float nextAttackTime;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();

        if (player == null)
        {
            Debug.LogError("AttackController: no PlayerMovement in this scene.", this);
        }
    }

    public void Attack()
    {
        if (player == null) return;

        // Ignore presses during the cooldown
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + cooldown;

        LevelAudio.PlayPlayerAttack();


        // Build the attack box in front of the player, on the side they're facing
        Vector3 center = GetBoxCenter();
        Vector3 halfExtents = new Vector3(boxSize.x * 0.5f, boxSize.y * 0.5f, 1f); // Z covers the 2D plane

        // Find every collider inside the box, including triggers
        Collider[] hits = Physics.OverlapBox(center, halfExtents, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);

        // Each enemy is damaged only once per attack, even if several of its colliders are inside the box
        HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

        foreach (Collider hit in hits)
        {
            MeleeMouse melee = hit.GetComponentInParent<MeleeMouse>();
            if (melee != null)
            {
                if (alreadyHit.Add(melee.gameObject))
                {
                    melee.TakeDamage(damage);
                }
                continue;
            }

            RangedMouse ranged = hit.GetComponentInParent<RangedMouse>();

            // Skip the Range box, so a mouse isn't hit just because the player stands inside its range
            if (ranged != null && hit != ranged.RangeCollider && alreadyHit.Add(ranged.gameObject))
            {
                ranged.TakeDamage(damage);
            }
        }
    }

    private Vector3 GetBoxCenter()
    {
        Vector3 pos = player.transform.position;
        return new Vector3(pos.x + player.FacingX * boxDistance, pos.y, pos.z);
    }

    // Shows the attack box in the Scene view while the game is running
    private void OnDrawGizmosSelected()
    {
        if (player == null || !Application.isPlaying) return;

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.35f);
        Gizmos.DrawCube(GetBoxCenter(), new Vector3(boxSize.x, boxSize.y, 2f));
    }
}


