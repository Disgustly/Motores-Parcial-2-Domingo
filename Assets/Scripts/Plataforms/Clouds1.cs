using UnityEngine;

public class PlataformaMovil2 : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float distancia = 2.0f;//Qué tan alto y bajo llegará desde su posición inicial
    public float velocidad = 1.5f;//Qué tan rápido sube y baja
    private Vector3 posicionInicial;

    void Start()
    {
        // Guarda el punto exacto donde se colocó la plataforma en la escena
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Calcula el movimiento suave usando una onda seno
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidad) * distancia;

        // Aplica la nueva altura manteniendo su X y Z originales
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);
    }
}
