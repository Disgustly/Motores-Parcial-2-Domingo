using UnityEngine;

public class Killbox : MonoBehaviour
{
    [SerializeField] private Transform initialSpawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CharacterController controller =
            other.GetComponent<CharacterController>();

        Rigidbody rb = other.GetComponent<Rigidbody>();

        // Disable CharacterController before teleporting
        if (controller != null)
            controller.enabled = false;

        // Determine respawn position
        Vector3 respawnPosition;

        if (Checkpoint.HasCheckpoint)
        {
            respawnPosition = Checkpoint.CurrentCheckpoint;
        }
        else
        {
            respawnPosition = initialSpawnPoint.position;
        }

        // Teleport player
        other.transform.position = respawnPosition;

        // Reset physics velocity
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Re-enable CharacterController
        if (controller != null)
            controller.enabled = true;

        Debug.Log("Player respawned!");
    }
}
