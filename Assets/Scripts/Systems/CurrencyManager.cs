using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    private int coins;

    //Forma de que otros scripts puedan acceder a la cantidad de monedas sin poder modificarla directamente
    public int Coins => coins;

    private const string SaveKey = "YarnCoins";





    private void Awake()
    {
        // Borrar copia
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        //Se rompe sin esto d:
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // PlayerPrefs Guardar variable de Yarn Balls 
        coins = PlayerPrefs.GetInt(SaveKey, 0);
        Debug.Log($"CurrencyManager loaded {coins} coins.");
    }



    //Agarrar Yarn Balls
    public void AddCoin()
    {
        coins++;
        Save();
    }

    // Adds a specific amount, for example a rewarded ad
    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        coins += amount;
        Save();
    }



    // Tienda
    public bool Spend(int amount)
    {
        if (coins < amount) return false;

        coins -= amount;
        Save();
        return true;
    }



    private void Save()
    {
        PlayerPrefs.SetInt(SaveKey, coins);
        PlayerPrefs.Save(); //Guardar
    }







    //Prueba monedas no funciona el counter


    [ContextMenu("Add 5 Coins (Test)")]
    private void AddTestCoins()
    {
        for (int i = 0; i < 5; i++)
        {
            AddCoin();
        }
    }

    [ContextMenu("Reset Coins (Test)")]
    private void ResetTestCoins()
    {
        coins = 0;
        Save();
    }
}


