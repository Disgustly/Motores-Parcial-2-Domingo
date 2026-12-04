using UnityEngine;
using UnityEngine.UI;

public class MenuAudio : MonoBehaviour
{
    [SerializeField] private AudioClip musicClip; 
    [SerializeField] private AudioClip clickClip;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        if (musicClip != null)
        {
            musicSource.Play();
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
            sfxSource.PlayOneShot(clickClip);
        }
    }
}

