using System.Collections;
using UnityEngine;

public class FantasmaAtaque : MonoBehaviour
{
    public float velocidad = 4f;
    public float vida = 20f;
    public float dañoAlJugador = 12f;
    [Header("Al ser golpeado por el jugador")]
    public float dañoDesdeEspada = 20f;
    private Transform jugador;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal = Color.white;

    void Start()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 15;
            colorOriginal = spriteRenderer.color;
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
        vida -= cantidad;
        StartCoroutine(FlashDanio());
        if (vida <= 0)
        {
            Destroy(gameObject);
        }
    }

    IEnumerator FlashDanio()
    {
        if (spriteRenderer == null)
        {
            yield break;
        }

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorOriginal;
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
