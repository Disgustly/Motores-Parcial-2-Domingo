using UnityEngine;

// Plays looping background music for this scene only.
// The music stops automatically when the scene unloads.
[RequireComponent(typeof(AudioSource))]
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [Range(0f, 1f)][SerializeField] private float volume = 0.5f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
    }

    private void Start()
    {
        if (music != null) source.Play();
    }

    private void OnDestroy()
    {
        if (source != null) source.Stop();
    }
}

