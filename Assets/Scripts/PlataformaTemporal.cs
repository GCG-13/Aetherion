using System.Collections;
using UnityEngine;

public class PlataformaTemporal : MonoBehaviour
{
    public float tiempoAntesDeCaer = 1.5f;
    public float tiempoParaReaparecer = 3f;
    public float intensidadVibracion = 0.05f;
    public bool parpadeoActivo = true;

    private Collider2D colision;
    private SpriteRenderer spriteRenderer;
    private Vector3 posicionOriginal;
    private bool desapareciendo;
    private bool jugadorEnPlataforma;

    void Start()
    {
        colision = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        posicionOriginal = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (desapareciendo)
        {
            return;
        }

        if (collision.gameObject.GetComponent<PlayerController>() != null && EsJugadorArriba(collision))
        {
            jugadorEnPlataforma = true;
            StartCoroutine(CicloPlataforma());
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            jugadorEnPlataforma = false;
        }
    }

    IEnumerator CicloPlataforma()
    {
        desapareciendo = true;
        float tiempo = 0f;

        while (tiempo < tiempoAntesDeCaer && jugadorEnPlataforma)
        {
            tiempo += Time.deltaTime;

            if (intensidadVibracion > 0f)
            {
                Vector3 vibracion = new Vector3(
                    Random.Range(-intensidadVibracion, intensidadVibracion),
                    Random.Range(-intensidadVibracion, intensidadVibracion),
                    0f);
                transform.position = posicionOriginal + vibracion;
            }

            if (parpadeoActivo && spriteRenderer != null)
            {
                float parpadeo = Mathf.PingPong(tiempo * 8f, 1f);
                Color color = spriteRenderer.color;
                color.a = Mathf.Lerp(0.3f, 1f, parpadeo);
                spriteRenderer.color = color;
            }

            yield return null;
        }

        DesactivarPlataforma();

        yield return new WaitForSeconds(tiempoParaReaparecer);

        ReactivarPlataforma();
    }

    private void DesactivarPlataforma()
    {
        if (colision != null)
        {
            colision.enabled = false;
        }
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        transform.position = posicionOriginal;
    }

    private void ReactivarPlataforma()
    {
        if (colision != null)
        {
            colision.enabled = true;
        }
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }
        desapareciendo = false;
    }

    private bool EsJugadorArriba(Collision2D collision)
    {
        Vector2 contacto = collision.contacts[0].point;
        Vector2 centroPlataforma = transform.position;
        return contacto.y > centroPlataforma.y + 0.1f;
    }
}
