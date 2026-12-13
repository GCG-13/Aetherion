using System.Collections;
using UnityEngine;

public class CorazonMorado : MonoBehaviour
{
    [Header("Corazón Morado del Jefe")]
    [Tooltip("Vida del corazón. La bola de fuego hace danio * 10 de daño (~1 bola por corazón con danio=1)")]
    public float vidaMaxima = 10f;
    [Tooltip("Vida que resta al jefe cuando este corazón es destruido")]
    public float dañoAlJefe = 250f;
    public float tiempoFlashMuerte = 0.15f;

    private float vidaActual;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal = Color.white;
    private bool destruido;

    void Awake()
    {
        vidaActual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 15;
            colorOriginal = spriteRenderer.color;
        }
    }

    public void RecibirDanioFuego(float cantidad)
    {
        if (destruido)
        {
            return;
        }

        vidaActual -= cantidad;
        if (vidaActual <= 0f)
        {
            destruido = true;
            NotificarJefe();
            StartCoroutine(Morir());
        }
    }

    void NotificarJefe()
    {
        JefeVida jefe = JefeVida.Instancia;
        if (jefe == null)
        {
            foreach (JefeVida candidato in Resources.FindObjectsOfTypeAll<JefeVida>())
            {
                if (candidato.gameObject.scene.IsValid())
                {
                    jefe = candidato;
                    break;
                }
            }
        }

        if (jefe != null && jefe.isActiveAndEnabled)
        {
            jefe.RecibirDanio(dañoAlJefe);
        }
        else
        {
            JefeVida.RegistrarDanioPendiente(dañoAlJefe);
        }
    }

    IEnumerator Morir()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }
        yield return new WaitForSeconds(tiempoFlashMuerte);
        Destroy(gameObject);
    }
}
