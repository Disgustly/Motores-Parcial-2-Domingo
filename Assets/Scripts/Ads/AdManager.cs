using UnityEngine;

public class AdManager : MonoBehaviour
{
    public InitializateAd initializeAds;
    public AdsRewarded rewardedAds;

    [Header("Rewards")]
    [Tooltip("Lives given when the player finishes a rewarded ad")]
    [SerializeField] private int lifeReward = 2;

    public static AdManager instance { get; private set; }

    // True when a rewarded ad is loaded and the button can use it
    public bool IsRewardedReady => rewardedAds != null && rewardedAds.IsReady;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (initializeAds != null)
            initializeAds.OnLevelPlayInitialized += HandleInitialized;

        if (rewardedAds != null)
            rewardedAds.OnAdRewarded += HandleAdRewarded;
    }

    private void OnDisable()
    {
        if (initializeAds != null)
            initializeAds.OnLevelPlayInitialized -= HandleInitialized;

        if (rewardedAds != null)
            rewardedAds.OnAdRewarded -= HandleAdRewarded;
    }

    private void HandleAdRewarded()
    {
        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.GainLives(lifeReward);
        }
        else
        {
            Debug.LogError("AdManager: no LivesManager found. The reward was not given.", this);
        }
    }

    private void HandleInitialized()
    {
        if (rewardedAds != null)
        {
            rewardedAds.LoadRewardedAd();
        }
    }

    // Called by LifeAdButton
    public void ShowRewardedAd()
    {
        if (rewardedAds != null)
        {
            rewardedAds.ShowRewardedAd();
        }
        else
        {
            Debug.LogWarning("AdsRewarded is not assigned in AdManager.");
        }
    }
}


