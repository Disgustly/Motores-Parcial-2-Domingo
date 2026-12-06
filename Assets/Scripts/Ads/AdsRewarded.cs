using UnityEngine;
using Unity.Services.LevelPlay;
using System;

public class AdsRewarded : MonoBehaviour
{
    // True when an ad is loaded and can be shown
    public bool IsReady => rewardedAd != null && rewardedAd.IsAdReady();

    [SerializeField] private string adUnitId = "c7mpyy359nma63t7";
    public event Action OnAdRewarded;

    private LevelPlayRewardedAd rewardedAd;

    private void Awake()
    {
        rewardedAd = new LevelPlayRewardedAd(adUnitId);

        rewardedAd.OnAdLoaded += AdLoaded;
        rewardedAd.OnAdLoadFailed += AdLoadFailed;
        rewardedAd.OnAdDisplayed += AdDisplayed;
        rewardedAd.OnAdClosed += AdClosed;

        rewardedAd.OnAdRewarded += (info, reward) =>
        {
            Debug.Log("RECOMPENSA RECIBIDA");
            OnAdRewarded?.Invoke();
        };
    }

    public void LoadRewardedAd()
    {
        Debug.Log("Cargando Rewarded...");
        rewardedAd.LoadAd();
    }

    public void ShowRewardedAd()
    {
        if (rewardedAd.IsAdReady())
        {
            Debug.Log("Mostrando Rewarded");
            rewardedAd.ShowAd();
        }
        else
        {
            Debug.LogWarning("Rewarded no listo");
        }
    }

    private void AdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("REWARDED CARGADO");
    }

    private void AdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogError("ERROR CARGANDO: " + error);
    }

    private void AdDisplayed(LevelPlayAdInfo info)
    {
        Debug.Log("ANUNCIO MOSTRADO");
    }

    private void AdClosed(LevelPlayAdInfo info)
    {
        Debug.Log("ANUNCIO CERRADO");

        LoadRewardedAd();
    }
}