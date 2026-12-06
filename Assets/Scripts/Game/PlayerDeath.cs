using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private void OnEnable()
    {
        LivesManager.OnOutOfLives += Die;
    }

    private void OnDisable()
    {
        LivesManager.OnOutOfLives -= Die;
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}

