using UnityEngine;

public class GoldenCloud : MonoBehaviour
{
    [SerializeField] private WinPanel winPanel;

    private bool hasWon;

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon) return;

        // Only the player can finish the level
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        hasWon = true;

        LevelAudio.PlayVictory();

        winPanel.Show();
    }
}


