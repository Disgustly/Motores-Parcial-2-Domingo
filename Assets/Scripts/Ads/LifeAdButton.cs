using UnityEngine;
using UnityEngine.UI;

// Put this on an empty object next to the lives timer.
// Drag your "Watch ad? +2 lives" button into the field.
public class LifeAdButton : MonoBehaviour
{
    [SerializeField] private Button watchAdButton;

    [Tooltip("Show the button when lives are this number or fewer")]
    [SerializeField] private int showAtOrBelowLives = 3;

    [Tooltip("Only show the button when an ad is loaded. Turn off to check the layout before the ad ID exists.")]
    [SerializeField] private bool requireAdReady = true;

    private void Awake()
    {
        watchAdButton.onClick.AddListener(OnWatchAdClicked);
        SetVisible(false);
    }

    private void Update()
    {
        if (LivesManager.Instance == null)
        {
            SetVisible(false);
            return;
        }

        bool lowLives = LivesManager.Instance.Lives <= showAtOrBelowLives;
        bool adReady = !requireAdReady || (AdManager.instance != null && AdManager.instance.IsRewardedReady);

        SetVisible(lowLives && adReady);
    }

    private void SetVisible(bool visible)
    {
        if (watchAdButton.gameObject.activeSelf != visible)
            watchAdButton.gameObject.SetActive(visible);
    }

    private void OnWatchAdClicked()
    {
        if (AdManager.instance == null)
        {
            Debug.LogError("LifeAdButton: no AdManager in this scene. Start the game from MainMenu.", this);
            return;
        }

        AdManager.instance.ShowRewardedAd();
    }
}


