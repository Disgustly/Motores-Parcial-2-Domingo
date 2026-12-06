using UnityEngine;

public class LifePickup : MonoBehaviour
{
    [Tooltip("The player can only collect this with at least this many lives")]
    [SerializeField] private int minLivesToCollect = 4;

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

        // Not enough lives: leave the pickup in the level
        if (LivesManager.Instance.Lives < minLivesToCollect) return;

        collected = true;

        // GainLife() adds 1 life and never goes above the maximum
        LivesManager.Instance.GainLife();

        LevelAudio.PlayLifePickup();

        Destroy(gameObject);
    }
}

