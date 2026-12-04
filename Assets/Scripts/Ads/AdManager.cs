using UnityEngine;

public class AdManager : MonoBehaviour
{
    public InitializateAd initializeAds;
    public AdsRewarded rewardedAds;

    [SerializeField] private int rewardAmount = 10; 

    public static AdManager instance { get; private set; }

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
        Debug.Log("RECOMPENSA RECIBIDA");

      
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddCoins(rewardAmount);
        }
        else
        {
            Debug.LogError("No CurrencyManager found. The reward was not given.", this);
        }
    }

    private void HandleInitialized()
    {
        Debug.Log("HANDLE INITIALIZED");

        if (rewardedAds != null)
        {
            rewardedAds.LoadRewardedAd();
        }
    }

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
