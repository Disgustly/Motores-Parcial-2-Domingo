using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : MonoBehaviour
{
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button menuButton;

    [Tooltip("Leave empty to load the next scene in Build Settings")]
    [SerializeField] private string nextLevelSceneName = "";

    [SerializeField] private string menuSceneName = "MainMenu";

    public void Show()
    {
        gameObject.SetActive(true);

        // Disable Next Level if there is no scene after this one
        nextLevelButton.interactable = HasNextLevel();

        // Freeze the level behind the panel
        Time.timeScale = 0f;
    }

    private bool HasNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelSceneName)) return true;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        return nextIndex < SceneManager.sceneCountInBuildSettings;
    }

    // Hooked to the NextLevel button
    public void NextLevel()
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(nextLevelSceneName))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        else
            SceneManager.LoadScene(nextLevelSceneName);
    }

    // Hooked to the Menu button
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}

