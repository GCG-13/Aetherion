using System.Collections;
using UnityEngine;

public class JefeInvocadorAtaques : MonoBehaviour
{
    [Header("Prefabs de Ataques")]
    public GameObject prefabFantasma;
    public GameObject prefabBolaEnergia;
    public GameObject prefabEspadaLluvia;
    public Transform jugador;

    [Header("Tiempos de Invocación")]
    public float tiempoMinimoAtaque = 5f;
    public float tiempoMaximoAtaque = 6.5f;
    [Tooltip("Pausa extra tras cada ataque antes del siguiente")]
    public float descansoTrasAtaque = 1.5f;

    [Header("Distancias de Spawn")]
    [Tooltip("Distancia horizontal mínima entre el jugador y los spawns")]
    public float distanciaMinimaSpawn = 2.5f;
    [Tooltip("Desplazamiento aleatorio extra del patrón de lluvia de espadas")]
    public float variacionLluvia = 3f;
    public float separacionEspadas = 3f;

    void Start()
    {
        if (jugador == null)
        {
            jugador = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        StartCoroutine(BucleDeAtaques());
    }

    IEnumerator BucleDeAtaques()
    {
        while (true)
        {
            float tiempoEspera = Random.Range(tiempoMinimoAtaque, tiempoMaximoAtaque);
            yield return new WaitForSeconds(tiempoEspera);

            int tipoAtaque = Random.Range(0, 3);

            if (tipoAtaque == 0)
            {
                InvocarFantasma();
            }
            else if (tipoAtaque == 1)
            {
                InvocarBolaEnergia();
            }
            else
            {
                InvocarLluviaEspadas();
            }

            yield return new WaitForSeconds(descansoTrasAtaque);
        }
    }

    float OffsetHorizontalConMargen(float min, float max)
    {
        float x = Random.Range(min, max);
        if (Mathf.Abs(x) < distanciaMinimaSpawn)
        {
            x = (x < 0f ? -1f : 1f) * distanciaMinimaSpawn * Random.Range(1f, 1.8f);
        }
        return x;
    }

    void InvocarFantasma()
    {
        if (prefabFantasma != null && jugador != null)
        {
            Vector2 posicionSpawn = (Vector2)jugador.position + new Vector2(OffsetHorizontalConMargen(-7f, 7f), Random.Range(4f, 6f));
            Instantiate(prefabFantasma, posicionSpawn, Quaternion.identity);
        }
    }

    void InvocarBolaEnergia()
    {
        if (prefabBolaEnergia != null && jugador != null)
        {
            Vector2 posicionSpawn = (Vector2)jugador.position + new Vector2(OffsetHorizontalConMargen(-8f, 8f), Random.Range(3f, 5f));
            Instantiate(prefabBolaEnergia, posicionSpawn, Quaternion.identity);
        }
    }

    void InvocarLluviaEspadas()
    {
        if (prefabEspadaLluvia != null && jugador != null)
        {
            float xJugador = jugador.position.x + Random.Range(-variacionLluvia, variacionLluvia);
            for (int i = -2; i <= 2; i++)
            {
                Vector2 posicionSpawn = new Vector2(xJugador + (i * separacionEspadas), jugador.position.y + 10f);
                Instantiate(prefabEspadaLluvia, posicionSpawn, Quaternion.identity);
            }
        }
    }
}
