using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public class InitializateAd : MonoBehaviour
{
    [Tooltip("LevelPlay App Key for the Android app. Used in builds and in the Editor.")]
    [SerializeField] private string androidAppKey = "2a458911d";

    public event Action OnLevelPlayInitialized;

    private void Start()
    {
        // If a persistent AdManager already uses another InitializateAd, this copy must not start SDK init again
        if (AdManager.instance != null && AdManager.instance.initializeAds != this)
        {
            return;
        }

        Debug.Log("APP KEY: " + androidAppKey);

        if (string.IsNullOrEmpty(androidAppKey))
        {
            Debug.LogWarning("AppKey vacía");
            return;
        }

        LevelPlay.OnInitSuccess += HandleInitSuccess;
        LevelPlay.OnInitFailed += HandleInitFailed;

        LevelPlay.Init(androidAppKey);
    }

    private void Update()
    {
        // Debug only: delete this block before building for devices
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("Probando Init otra vez");
            LevelPlay.Init(androidAppKey);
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
