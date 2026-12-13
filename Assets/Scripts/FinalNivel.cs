using UnityEngine;
using System.Collections;

public class FinalNivel : MonoBehaviour
{
    [Header("Referencias")]
    public MenuInicioAetherion menuInicio;
    public CronometroPartida cronometro;

    [Header("Corazón Final (Melocotón)")]
    public float vidaCorazon = 30f;
    public float dañoPorGolpeEspada = 15f;
    public float tiempoFlashDanio = 0.08f;

    private float vidaActual;
    private SpriteRenderer spritePrincipal;
    private Color colorOriginal = Color.white;
    private Coroutine flashCoroutine;

    void Awake()
    {
        vidaActual = vidaCorazon;
        spritePrincipal = GetComponent<SpriteRenderer>();
        if (spritePrincipal != null)
        {
            colorOriginal = spritePrincipal.color;
        }
    }

    bool JefeDerrotado()
    {
        if (JefeVida.Instancia != null)
        {
            return JefeVida.Instancia.vidaActual <= 0f;
        }

        return FindObjectsOfType<CorazonMorado>().Length == 0;
    }

    bool PuedeSerDañado()
    {
        if (JefeDerrotado())
        {
            return true;
        }

        Debug.Log("[FinalNivel] Corazón sellado: destruye los 4 corazones morados del jefe primero.");
        return false;
    }

    public void RecibirDanioEspada()
    {
        if (!PuedeSerDañado())
        {
            return;
        }
        AplicarDanio(dañoPorGolpeEspada);
    }

    public void RecibirDanioFuego(float cantidad)
    {
        if (!PuedeSerDañado())
        {
            return;
        }
        AplicarDanio(cantidad);
    }

    void AplicarDanio(float cantidad)
    {
        vidaActual -= cantidad;
        FlashDanio();

        if (vidaActual <= 0f)
        {
            ActivarVictoria();
        }
    }

    void FlashDanio()
    {
        if (spritePrincipal == null)
        {
            return;
        }
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(RutinaFlash());
    }

    IEnumerator RutinaFlash()
    {
        spritePrincipal.color = Color.red;
        yield return new WaitForSeconds(tiempoFlashDanio);
        if (spritePrincipal != null)
        {
            spritePrincipal.color = colorOriginal;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Espada"))
        {
            RecibirDanioEspada();
        }
    }

    public void ActivarVictoria()
    {
        Time.timeScale = 0f;

        if (cronometro != null)
        {
            cronometro.DetenerCronometro();
        }

        if (menuInicio != null)
        {
            menuInicio.MostrarVictoria();
        }
    }
}
