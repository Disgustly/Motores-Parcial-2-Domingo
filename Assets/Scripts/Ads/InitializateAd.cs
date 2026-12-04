using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public class InitializateAd : MonoBehaviour
{
    [SerializeField] private string androidAppKey;
    [SerializeField] private string iosAppKey;

    public event Action OnLevelPlayInitialized;

    private string appKey;

    private void Awake()
    {
#if UNITY_IOS
        appKey = iosAppKey;
#elif UNITY_ANDROID || UNITY_EDITOR
        appKey = androidAppKey;
#endif
    }

    private void Start()
    {
        // If a persistent AdManager already uses another InitializateAd, this copy must not start SDK init again
        if (AdManager.instance != null && AdManager.instance.initializeAds != this)
        {
            return;
        }

        Debug.Log("APP KEY: " + appKey);

        if (string.IsNullOrEmpty(appKey))
        {
            Debug.LogWarning("AppKey vacía");
            return;
        }

        LevelPlay.OnInitSuccess += HandleInitSuccess;
        LevelPlay.OnInitFailed += HandleInitFailed;

        LevelPlay.Init(appKey);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("Probando Init otra vez");
            LevelPlay.Init(appKey);
        }
    }


    private void HandleInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log("LevelPlay Initialized...");
        OnLevelPlayInitialized?.Invoke();
    }

    private void HandleInitFailed(LevelPlayInitError error)
    {
        Debug.LogError($"INIT FAILED: {error.ErrorCode} - {error.ErrorMessage}");
    }

    private void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= HandleInitSuccess;
        LevelPlay.OnInitFailed -= HandleInitFailed;
    }
}