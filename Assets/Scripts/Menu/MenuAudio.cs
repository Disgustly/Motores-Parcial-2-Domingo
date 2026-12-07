using UnityEngine;
using UnityEngine.UI;

public class MenuAudio : MonoBehaviour
{
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;

    [Header("Volume")]
    [Tooltip("Menu music volume. 0 is silent, 1 is full.")]
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.3f;

    [Tooltip("Button click volume")]
    [Range(0f, 1f)][SerializeField] private float clickVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        if (musicClip != null)
        {
            musicSource.Play();
        }
    }

    private void OnValidate()
    {
        // Lets you change the music volume in the Inspector and hear it while the game runs
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }

    private void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        if (clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip, clickVolume);
        }
    }
}


