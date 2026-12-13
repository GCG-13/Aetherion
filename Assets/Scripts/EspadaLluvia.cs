using System.Collections;
using UnityEngine;

public class EspadaLluvia : MonoBehaviour
{
    public float velocidadCaida = 18f;
    public float tiempoAdvertencia = 1f;
    [Range(0f, 0.5f)]
    public float variacionAdvertencia = 0.25f;
    public float dañoAlJugador = 15f;
    private bool estaCayendo = false;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal = Color.white;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 15;
            colorOriginal = spriteRenderer.color;
        }

        StartCoroutine(RutinaAtaqueEspada());
    }

    IEnumerator RutinaAtaqueEspada()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 0.85f, 0.3f, 0.65f);
        }

        yield return new WaitForSeconds(tiempoAdvertencia + Random.Range(0f, variacionAdvertencia));

        estaCayendo = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorOriginal;
        }
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        if (estaCayendo)
        {
            transform.Translate(Vector3.down * velocidadCaida * Time.deltaTime);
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
            Destroy(gameObject);
        }
        else if (!collision.CompareTag("Enemy") && !collision.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }
}
