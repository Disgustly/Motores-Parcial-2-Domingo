using System;
using System.Collections.Generic;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [Serializable]
    public class ScreenEntry
    {
        public string screenName; // Nombre de los paneles
        public GameObject panel;  // Panel mostrado
    }


    [SerializeField] private ScreenEntry[] screens;
    [SerializeField] private string startScreen = "MainMenu";



    private readonly Stack<string> history = new Stack<string>(); // Screens a las que podemos volver
    private string currentScreen;


    private void Start()
    {
        SetScreen(startScreen);
    }



    // Abrir otra screen y recordar de la que venimos, para poder volver con Back()
    public void Show(string screenName)
    {
        if (currentScreen != null && screenName != currentScreen)
        {
            history.Push(currentScreen);
        }

        SetScreen(screenName);
    }

    // Vuelve a la pantalla anterior. No hace nada si no hay ninguna.
    public void Back()
    {
        if (history.Count == 0) return;


        SetScreen(history.Pop());

    }

    // Oculta todos los paneles, luego muestra solo el solicitado
    private void SetScreen(string screenName)
    {
   
        if (Array.Find(screens, s => s.screenName == screenName) == null)
        {
            Debug.LogError($"ScreenManager: no screen named '{screenName}'.", this);
            return;
        }                                                                                // verifica que el nombre de la pantalla exista en la lista de pantallas

        foreach (ScreenEntry entry in screens)
        {
            entry.panel.SetActive(entry.screenName == screenName);
        }

        currentScreen = screenName;
    }
}

