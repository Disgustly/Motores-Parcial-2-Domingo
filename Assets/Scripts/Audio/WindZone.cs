using System.Collections;
using UnityEngine;

// Put this on an empty object that covers the cloud area.
// Needs a BoxCollider with Is Trigger ON, and an AudioSource with the wind clip.
[RequireComponent(typeof(AudioSource))]
public class WindZone : MonoBehaviour
{
    [Range(0f, 1f)][SerializeField] private float windVolume = 0.6f;
    [SerializeField] private float fadeTime = 1.5f;

    private AudioSource wind;
    private Coroutine fadeRoutine;

    // Counts colliders, so overlapping cloud colliders don't cut the sound early
    private int playerInside;

    private void Awake()
    {
        wind = GetComponent<AudioSource>();
        wind.loop = true;
        wind.playOnAwake = false;
        wind.spatialBlend = 0f;
        wind.volume = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        playerInside++;
        if (playerInside == 1) FadeTo(windVolume);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        playerInside = Mathf.Max(0, playerInside - 1);
        if (playerInside == 0) FadeTo(0f);
    }

    private void FadeTo(float target)
    {
        if (target > 0f && !wind.isPlaying) wind.Play();

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(Fade(target));
    }

    private IEnumerator Fade(float target)
    {
        float start = wind.volume;
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            wind.volume = Mathf.Lerp(start, target, t / fadeTime);
            yield return null;
        }

        wind.volume = target;
        if (target == 0f) wind.Stop();
    }
}


