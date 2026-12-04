using UnityEngine;
using UnityEngine.UI;

public class LivesDisplay : MonoBehaviour
{
    [SerializeField] private Image[] lifeIcons;     // The fish images, left to right
    [SerializeField] private Sprite lifeSprite;     // The coloured fish
    [SerializeField] private Sprite lifeGoneSprite; // The grey fish (LifeGone)

    private int lastShownLives = -1; // Remembers the last value, so we only log changes

    private void Update()
    {
        // If the lives manager is missing, say so once and stop
        if (LivesManager.Instance == null)
        {
            Debug.LogWarning("LivesDisplay: no LivesManager in this scene.", this);
            return;
        }

        int lives = LivesManager.Instance.Lives;

        // Only update the icons when the number changes
        if (lives == lastShownLives) return;

        lastShownLives = lives;
        Debug.Log($"LivesDisplay: showing {lives} lives.", this);

        // Fish up to the current life count stay coloured, the rest turn grey
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] == null)
            {
                Debug.LogWarning($"LivesDisplay: Life Icons element {i} is empty.", this);
                continue;
            }

            lifeIcons[i].sprite = i < lives ? lifeSprite : lifeGoneSprite;
        }
    }
}


