using UnityEngine;

public class CheckpointArbol : MonoBehaviour
{
    public ParticleSystem particulasActivacion;
    public Light luzCheckpoint;
    public Color colorActivo = Color.green;
    public Color colorInactivo = Color.gray;
    public float intensidadActiva = 2f;
    public float intensidadInactiva = 0.5f;

    private bool activo;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;

    void Start()
    {
        activo = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            colorOriginal = spriteRenderer.color;
        }

        if (luzCheckpoint != null)
        {
            luzCheckpoint.color = colorInactivo;
            luzCheckpoint.intensity = intensidadInactiva;
        }

        if (particulasActivacion != null)
        {
            particulasActivacion.Stop();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null && !activo)
        {
            ActivarCheckpoint();
        }
    }

    private void ActivarCheckpoint()
    {
        activo = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.EstablecerCheckpoint(transform.position);
        }

        if (luzCheckpoint != null)
        {
            luzCheckpoint.color = colorActivo;
            luzCheckpoint.intensity = intensidadActiva;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorOriginal + new Color(0.2f, 0.2f, 0.2f, 0f);
        }

        if (particulasActivacion != null)
        {
            particulasActivacion.Play();
        }
    }

    public void DesactivarCheckpoint()
    {
        activo = false;

        if (luzCheckpoint != null)
        {
            luzCheckpoint.color = colorInactivo;
            luzCheckpoint.intensity = intensidadInactiva;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorOriginal;
        }

        if (particulasActivacion != null)
        {
            particulasActivacion.Stop();
        }
    }
}
