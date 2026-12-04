using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(AudioSource))]
public class GoldenCloud : MonoBehaviour
{
    [SerializeField] private AudioClip winSound;                
    [SerializeField] private string mainMenuSceneName = "MainMenu"; 
    [SerializeField] private float waitBeforeMenu = 2f;         


    
    private AudioSource audioSource;
    private bool reached; // Para que no se repita

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }



   
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player")) return;

        reached = true;
        StartCoroutine(FinishLevel());
    }



    private IEnumerator FinishLevel()
    {
        // Sonidito
        if (winSound != null)
        {

            audioSource.PlayOneShot(winSound);

        }

       
        yield return new WaitForSecondsRealtime(waitBeforeMenu);

        
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}

