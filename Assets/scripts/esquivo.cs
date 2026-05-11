using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class esquivo : MonoBehaviour
{
    [Header("Configuración")]
    public float distanciaMovimiento = 3.0f;
    
    private Vector3 posicionInicial;
    public bool estaVivo = true; // La hacemos pública para que el enemigo la vea
    private int carrilActual = 0; // 0 es el centro

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!estaVivo) return;

        // Movimiento por carriles (-1, 0, 1)
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (carrilActual > -1) carrilActual--; 
            ActualizarPosicion();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (carrilActual < 1) carrilActual++;
            ActualizarPosicion();
        }
    }

    void ActualizarPosicion()
    {
        float nuevaX = posicionInicial.x + (carrilActual * distanciaMovimiento);
        transform.position = new Vector3(nuevaX, transform.position.y, transform.position.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            Morir();
        }
    }

    void Morir()
    {
        estaVivo = false;
        Debug.Log("¡Game Over!");
        if(GetComponent<Renderer>()) 
            GetComponent<Renderer>().material.color = Color.red;
    }
}