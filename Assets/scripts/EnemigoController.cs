using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemigoController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform Plane; 
    // Aquí el tipo de dato debe ser el nombre de tu clase: "esquivo"
    public esquivo scriptJugador; 

    [Header("Configuración")]
    public float distanciaMovimiento = 3.0f;
    public float velocidadCaida = 8.0f;
    public float incrementoVelocidad = 0.5f;

    private Vector3 posicionInicial;
    private float velocidadActual;

    void Start()
    {
        velocidadActual = velocidadCaida;
        posicionInicial = transform.position;
        
        // Buscamos el script por el nombre correcto de la clase
        if (scriptJugador == null) 
            scriptJugador = GameObject.FindObjectOfType<esquivo>();

        ReiniciarEnemigo();
    }

    void Update()
    {
        // Verificamos que el script exista y si el jugador sigue vivo
        if (scriptJugador != null && !scriptJugador.estaVivo) return;

        // Space.World para que siempre caiga recto
        transform.Translate(Vector3.down * velocidadActual * Time.deltaTime, Space.World);
    }

    public void ReiniciarEnemigo()
    {
        int carril = Random.Range(-1, 2); 
        float nuevaX = posicionInicial.x + (carril * distanciaMovimiento);
        transform.position = new Vector3(nuevaX, posicionInicial.y, posicionInicial.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Si choca con el plano
        if (collision.transform == Plane)
        {
            velocidadActual += incrementoVelocidad;
            ReiniciarEnemigo();
        }

        // Si choca con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            ReiniciarEnemigo();
        }
    }
}