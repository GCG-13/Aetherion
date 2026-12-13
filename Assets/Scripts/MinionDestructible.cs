using UnityEngine;

public class MinionDestructible : MonoBehaviour
{
    [Header("Estadísticas del Minion")]
    public float velocidad = 4.5f;
    public float vidaMaxima = 15f;
    private float vidaActual;
    public float dañoAlJugador = 12f;
    [Header("Al ser golpeado por el jugador")]
    public float dañoDesdeEspada = 20f;
    private Transform jugador;

    void Start()
    {
        vidaActual = vidaMaxima;

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 15;
        }
    }

    void Update()
    {
        if (jugador != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, jugador.position, velocidad * Time.deltaTime);
        }
    }

    public void RecibirDaño(float cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            if (EstadisticasPartida.Instancia != null)
            {
                EstadisticasPartida.Instancia.RegistrarEnemigoEliminado();
            }
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RecibirDaño(dañoAlJugador);
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Espada"))
        {
            RecibirDaño(dañoDesdeEspada);
        }
    }
}
