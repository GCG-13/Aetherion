using System.Collections;
using UnityEngine;

public class EfectoAcido : MonoBehaviour
{
    [Header("Configuración de Ácido / Corrosión")]
    public float dañoPorSegundo = 8f;
    public float duracionTotal = 3f;
    public float intervaloTick = 0.5f;
    public Color colorAcido = new Color(0.5f, 1f, 0.5f, 1f);

    public void AplicarAcido(PlayerController jugador)
    {
        StartCoroutine(RutinaAcido(jugador));
    }

    IEnumerator RutinaAcido(PlayerController jugador)
    {
        float tiempoTranscurrido = 0f;
        SpriteRenderer spriteJugador = jugador.GetComponent<SpriteRenderer>();
        Color colorOriginal = spriteJugador != null ? spriteJugador.color : Color.white;

        while (tiempoTranscurrido < duracionTotal)
        {
            float dañoAplicado = dañoPorSegundo * intervaloTick;
            jugador.RecibirDaño(dañoAplicado);

            if (spriteJugador != null)
            {
                spriteJugador.color = colorAcido;
            }

            yield return new WaitForSeconds(intervaloTick);

            if (spriteJugador != null)
            {
                spriteJugador.color = colorOriginal;
            }

            tiempoTranscurrido += intervaloTick;
        }

        if (spriteJugador != null)
        {
            spriteJugador.color = colorOriginal;
        }
    }
}
