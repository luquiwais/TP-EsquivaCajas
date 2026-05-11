using UnityEngine;

public class esquivo : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float distanciaMovimiento = 3.0f; // Cuánto se desplaza desde el centro
    
    private Vector3 posicionInicial;
    private bool estaVivo = true;

    void Start()
    {
        // Guardamos la posición donde arranca el jugador como el "centro"
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!estaVivo) return;

        // Movimiento a la Izquierda
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoverA(posicionInicial.x - distanciaMovimiento);
        }

        // Movimiento a la Derecha
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoverA(posicionInicial.x + distanciaMovimiento);
        }

        // Opcional: Volver al centro con otra tecla (ej. Espacio)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            MoverA(posicionInicial.x);
        }
    }

    void MoverA(float nuevaX)
    {
        transform.position = new Vector3(nuevaX, transform.position.y, transform.position.z);
    }

    // Detectar si algo choca al jugador
    private void OnCollisionEnter(Collision collision)
    {
        // Puedes filtrar por un Tag si quieres que solo ciertos objetos lo maten
        Morir();
    }

    // Si usas triggers (objetos sin físicas sólidas)
    private void OnTriggerEnter(Collider other)
    {
        Morir();
    }

    void Morir()
    {
        estaVivo = false;
        Debug.Log("¡El jugador ha muerto!");
        
        // Aquí podrías desactivar el objeto, cambiar color o reiniciar nivel
        gameObject.GetComponent<Renderer>().material.color = Color.red;
        // Destroy(gameObject); // Opcional: eliminar al jugador
    }
}