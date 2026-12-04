using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public static Vector3 CurrentCheckpoint;
    public static bool HasCheckpoint = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CurrentCheckpoint = other.transform.position;
            HasCheckpoint = true;

            Debug.Log("Checkpoint activated!");
        }
    }
}
