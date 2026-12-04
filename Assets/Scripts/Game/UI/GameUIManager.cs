using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private ScreenManager screens;  //Escena de screenmanager
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        Time.timeScale = 1f;

        // Mismo volumen que el menú 
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
    }




    // Pause button on the HUD
    public void Pause()
    {
        Time.timeScale = 0f; //Pausa
        screens.Show("Pause");
    }




    public void Continue()
    {
        Time.timeScale = 1f; //Continuar
        screens.Back();
    }



    // Menu button
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Resetea la escena
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Volume slider
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }
}

