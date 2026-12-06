using UnityEngine;

public class YarnBall : MonoBehaviour
{
    private bool collected; 

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        collected = true;

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddCoin(); 
        }
        else
        {
            Debug.LogError("YarnBall: no CurrencyManager in this scene. Start the game from MainMenu.", this);
        }

        LevelAudio.PlayYarnPickup();

        Destroy(gameObject);
    }
}

