using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Necesario para usar TextMeshPro

public class CronometroUI : MonoBehaviour
{
    [Header("Referencias")]
    public TextMeshProUGUI textoTiempo; // Arrastrá aquí el objeto de texto
    public esquivo scriptJugador;     // Arrastrá aquí al jugador

    private float tiempoTranscurrido = 0f;

    void Update()
    {
        // Solo sumamos tiempo si el jugador existe y está vivo
        if (scriptJugador != null && scriptJugador.estaVivo)
        {
            tiempoTranscurrido += Time.deltaTime;
            
            // "F2" sirve para formatear el float con 2 decimales
            textoTiempo.text = "Tiempo: " + tiempoTranscurrido.ToString("F2") + "s";
        }
    }
}