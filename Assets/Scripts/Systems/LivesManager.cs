using UnityEngine;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance;

    [SerializeField] private int maxLives = 5;
    [SerializeField] private float minutesPerLife = 30f;

    // Segundos de inmunidad después de cada golpe
    [SerializeField] private float hitCooldown = 3f;

    // Cambia a través de GainLife() y LoseLife()
    public int Lives;

    private const string LivesKey = "PlayerLives";
    private const string NextLifeKey = "NextLifeTime";

    // Timer de recarga de vidas
    private DateTime nextLifeTime;

    // Momento (Time.time) hasta el que el jugador es invulnerable.
    // No se guarda a propósito: la inmunidad solo dura mientras el juego está abierto.
    private float invulnerableUntil;


    // Fired once when lives reach 0. Players subscribe to destroy themselves.
    public static event Action OnOutOfLives;
    [SerializeField] private float gameOverDelay = 2f;
    [SerializeField] private string menuSceneName = "MainMenu";
    private bool isGameOver;

    // Todas las vidas
    public bool IsFull => Lives >= maxLives;

    // True mientras el jugador está protegido tras un golpe
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    // Tiempo que falta para la siguiente vida. Si no hay timer, da 0.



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
        // Borra la copia si ya existe un manager
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Carga las vidas y la hora de la siguiente vida
        Lives = PlayerPrefs.GetInt(LivesKey, maxLives);

        long savedTime = long.Parse(PlayerPrefs.GetString(NextLifeKey, "0"));
        if (savedTime != 0)
        {
            nextLifeTime = DateTime.FromBinary(savedTime);
        }
    }




    private void Update()
    {
        // Ignora un duplicado que está a punto de eliminarse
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

        // Inicia el timer si faltan vidas y no hay uno activo
        if (nextLifeTime == DateTime.MinValue)
        {
            nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
            Save();
            return;
        }

        if (DateTime.Now < nextLifeTime) return;

        // Recupera una vida
        Lives++;

        // Reinicia el timer si todavía faltan vidas, si no lo para
        nextLifeTime = Lives < maxLives ? nextLifeTime.AddMinutes(minutesPerLife) : DateTime.MinValue;
        Save();
    }






    // Llamado por los enemigos mientras tocan al jugador.
    // Devuelve true solo si el golpe realmente cuenta.
    public bool TryHitPlayer()
    {
        if (IsInvulnerable) return false;
        if (Lives <= 0) return false;

        LoseLife();
        invulnerableUntil = Time.time + hitCooldown;
  

        // Hurt sound only if the player survives. At 0 lives the death sound plays instead.
        if (Lives > 0) LevelAudio.PlayPlayerHurt();
        return true;

    }





    // Quita una vida y empieza el timer de recarga
    // Quita una vida y empieza el timer de recarga
    public void LoseLife()
    {
        if (Lives <= 0) return;
        Lives--;
        if (nextLifeTime == DateTime.MinValue)
        {
            nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
        }
        Save();
        if (Lives == 0)
        {
            StartGameOver();
        }

    }
    private void StartGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        LevelAudio.PlayPlayerDeath();
        OnOutOfLives?.Invoke();
        StartCoroutine(GameOverRoutine());
    }
    private IEnumerator GameOverRoutine()
    {
        // Realtime, so the wait still works if Time.timeScale is 0
        yield return new WaitForSecondsRealtime(gameOverDelay);
        isGameOver = false;
        SceneManager.LoadScene(menuSceneName);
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


    // Adds several lives at once (used by the rewarded ad). Never goes above the max.
    public void GainLives(int amount)
    {
        if (amount <= 0 || Lives >= maxLives) return;

        Lives = Mathf.Min(Lives + amount, maxLives);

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


    [ContextMenu("Reset Lives (Test)")]
    private void ResetLivesTest()
    {
        Lives = maxLives;
        nextLifeTime = DateTime.MinValue;
        Save();
    }

}


