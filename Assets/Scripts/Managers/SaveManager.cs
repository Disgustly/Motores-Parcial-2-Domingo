using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveCurrency(int amount)
    {
        PlayerPrefs.SetInt("Currency", amount);
        PlayerPrefs.Save();
    }

    public int LoadCurrency()
    {
        return PlayerPrefs.GetInt("Currency", 0);
    }

    public void SaveLevel(int level)
    {
        PlayerPrefs.SetInt("Level", level);
        PlayerPrefs.Save();
    }

    public int LoadLevel()
    {
        return PlayerPrefs.GetInt("Level", 1);
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}