using UnityEngine;
using UnityEngine.UI;

// Put this on the Slider in the pause settings panel.
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    private const string VolumeKey = "MasterVolume";

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    // Runs each time the panel opens, so the slider shows the saved value
    private void OnEnable()
    {
        slider.minValue = 0f;
        slider.maxValue = 1f;

        // SetValueWithoutNotify avoids saving again just by opening the panel
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, 1f));

        slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;

        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    // Applies the saved volume every time a scene loads, even if the panel is closed.
    // Without this, Level would start at full volume until the slider is touched.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplySavedVolume()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
    }
}

