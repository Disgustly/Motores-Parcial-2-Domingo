using UnityEngine;

public class LifePickup : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        if (LivesManager.Instance == null)
        {
            Debug.LogError("LifePickup: no LivesManager in this scene. Start the game from MainMenu.", this);
            return;
        }

        // Already at full lives: leave the pickup in the level
        if (LivesManager.Instance.IsFull) return;

        collected = true;

        // GainLife() adds 1 life and never goes above the maximum
        LivesManager.Instance.GainLife();

        LevelAudio.PlayLifePickup();

        Destroy(gameObject);
    }
}


