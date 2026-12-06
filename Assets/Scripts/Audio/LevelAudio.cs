using UnityEngine;

// Plays the music and sound effects of the Level scene.
// Put it on one object in the Level scene, for example GameManager.
public class LevelAudio : MonoBehaviour
{
    public static LevelAudio Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip backgroundMusic;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.5f;

    [Header("Pickups")]
    [SerializeField] private AudioClip yarnPickup;
    [SerializeField] private AudioClip lifePickup;

    [Header("Player")]
    [SerializeField] private AudioClip playerAttack;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip playerDeath;
    [SerializeField] private AudioClip victory;

    [Header("Enemies")]
    [SerializeField] private AudioClip enemyHurt;
    [SerializeField] private AudioClip enemyDeath;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        Instance = this;

        // Music loops and has its own source so it can be stopped on victory
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.spatialBlend = 0f;
        musicSource.playOnAwake = false;

        // Effects are played from here, not from the player or enemies,
        // so they keep playing after those objects are destroyed
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;

        if (backgroundMusic != null) musicSource.Play();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    // Static wrappers: any script can call them without a reference.
    // If the scene has no LevelAudio, they do nothing.
    public static void PlayYarnPickup()
    {
        if (Instance != null) Instance.PlaySfx(Instance.yarnPickup);
    }

    public static void PlayLifePickup()
    {
        if (Instance != null) Instance.PlaySfx(Instance.lifePickup);
    }

    public static void PlayPlayerAttack()
    {
        if (Instance != null) Instance.PlaySfx(Instance.playerAttack);
    }

    public static void PlayPlayerHurt()
    {
        if (Instance != null) Instance.PlaySfx(Instance.playerHurt);
    }

    public static void PlayPlayerDeath()
    {
        if (Instance != null) Instance.PlaySfx(Instance.playerDeath);
    }

    public static void PlayEnemyHurt()
    {
        if (Instance != null) Instance.PlaySfx(Instance.enemyHurt);
    }

    public static void PlayEnemyDeath()
    {
        if (Instance != null) Instance.PlaySfx(Instance.enemyDeath);
    }

    public static void PlayVictory()
    {
        if (Instance == null) return;

        // Stop the level music so the victory sound stands out
        Instance.musicSource.Stop();
        Instance.PlaySfx(Instance.victory);
    }
}

