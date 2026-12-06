using UnityEngine;

public class LivesDisplay : MonoBehaviour
{
    [Tooltip("Alive fish icons, ordered left to right")]
    [SerializeField] private GameObject[] aliveIcons;

    [Tooltip("Dead (Lifenot) icons, same order as aliveIcons")]
    [SerializeField] private GameObject[] deadIcons;

    private int shownLives = -1;

    private void Update()
    {
        if (LivesManager.Instance == null) return;

        int lives = LivesManager.Instance.Lives;

        if (lives != shownLives)
            Refresh(lives);
    }

    private void Refresh(int lives)
    {
        shownLives = lives;

        for (int i = 0; i < aliveIcons.Length; i++)
        {
            bool isAlive = i < lives;

            aliveIcons[i].SetActive(isAlive);
            deadIcons[i].SetActive(!isAlive);
        }
    }
}


