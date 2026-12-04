using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuManager : MonoBehaviour
{
    
    [Header("Settings")]
    [SerializeField] private Slider volumeSlider;
    private const string VolumeKey = "MasterVolume";
    private void Start()
    {


        // PlayerPreft Guardar volumen
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
    }



    // Main menu buttons
    public void StartGame()
    {
        //El jugador no puede jugar sin vidas
        if (LivesManager.Instance != null && LivesManager.Instance.Lives <= 0)
        {
            return;
        }

        SceneManager.LoadScene("Levels"); //Cambiar nombre a la escena del juego
    }

    

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }

    [SerializeField] private Button startButton;

    private void Update()
    {
        if (LivesManager.Instance == null || startButton == null) return;

        // El botón solo se puede presionar mientras el jugador tenga al menos una vida
        startButton.interactable = LivesManager.Instance.Lives > 0;
    }

}