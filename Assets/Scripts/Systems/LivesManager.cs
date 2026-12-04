using UnityEngine;
using System;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance;

    [SerializeField] private int maxLives = 5;          
    [SerializeField] private float minutesPerLife = 30f;

    //Cambia atravez de GainLife() y LoseLife()
    public int Lives;

    private const string LivesKey = "PlayerLives";
    private const string NextLifeKey = "NextLifeTime";


    // Timertimertimertimer

    private DateTime nextLifeTime;





    //Todas las vidas
    public bool IsFull => Lives >= maxLives;

    // Tiempo que falta para la siguiente vida, si no hay timer da 0
    public TimeSpan TimeUntilNextLife
    {
        get
        {
            if (nextLifeTime == DateTime.MinValue) return TimeSpan.Zero;

            TimeSpan left = nextLifeTime - DateTime.Now;
            return left > TimeSpan.Zero ? left : TimeSpan.Zero;
        }
    }






    private void Awake()
    {
        // Borrar copia
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);



        // PlayerPrefs Guardar vidas y tiempo de la siguiente vida
        Lives = PlayerPrefs.GetInt(LivesKey, maxLives);

        long savedTime = long.Parse(PlayerPrefs.GetString(NextLifeKey, "0"));
        if (savedTime != 0)
        {

            nextLifeTime = DateTime.FromBinary(savedTime);
        }
    }



    private void Update() //Update para el timer de recarga de vidas
    {
        // Ignorar un duplicado que está a punto de ser eliminado
        if (Instance != this) return;

        if (Lives >= maxLives)
        {
            if (nextLifeTime != DateTime.MinValue)
            {
                nextLifeTime = DateTime.MinValue;
                Save();
            }
            return;
        }

        // Funciona timer porfi
        if (nextLifeTime == DateTime.MinValue)
        {
            nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
            Save();
            return;
        }

       
        if (DateTime.Now < nextLifeTime) return;

        // + 1 vida 
        Lives++;

        // Reinicia el timer si faltan vidas, sino no
        nextLifeTime = Lives < maxLives ? nextLifeTime.AddMinutes(minutesPerLife) : DateTime.MinValue;
        Save();
    }






    //Jugador lastimado
    public void LoseLife()
    {
        if (Lives <= 0) return;

        Lives--;

        // Empieza timer de vida
        if (nextLifeTime == DateTime.MinValue)
        {
            nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
        }

        Save();
    }





    // Cuando el jugador consigue una vida en el nivel
    public void GainLife()
    {
        if (Lives >= maxLives) return;

        Lives++;

        if (Lives >= maxLives)
        {
            nextLifeTime = DateTime.MinValue; 
        }

        Save();
    }





    private void Save()
    {
        PlayerPrefs.SetInt(LivesKey, Lives);
        PlayerPrefs.SetString(NextLifeKey, nextLifeTime.ToBinary().ToString());
        PlayerPrefs.Save();
    }






    
    [ContextMenu("Lose Life (Test)")]
    private void LoseLifeTest()
    {
        LoseLife();
    }
}

