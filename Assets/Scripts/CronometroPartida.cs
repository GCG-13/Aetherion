using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CronometroPartida : MonoBehaviour
{
    [Header("Referencias de Texto (Usa una)")]
    public TMP_Text textoTMP;
    public Text textoClasico;

    [Header("Estado")]
    public bool cronometroActivo = true;
    private float tiempoTranscurrido = 0f;

    void Update()
    {
        if (!cronometroActivo) return;

        tiempoTranscurrido += Time.deltaTime;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
        int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
        int centesimas = Mathf.FloorToInt((tiempoTranscurrido * 100f) % 100f);

        string formato = $"{minutos:00}:{segundos:00}.{centesimas:00}";

        if (textoTMP != null)
        {
            textoTMP.text = formato;
        }

        if (textoClasico != null)
        {
            textoClasico.text = formato;
        }
    }

    public void DetenerCronometro()
    {
        cronometroActivo = false;
    }

    public void ReiniciarCronometro()
    {
        tiempoTranscurrido = 0f;
        cronometroActivo = true;
        ActualizarTexto();
    }

    public void OcultarVisual()
    {
        if (textoTMP != null)
        {
            textoTMP.enabled = false;
        }
        if (textoClasico != null)
        {
            textoClasico.enabled = false;
        }
    }

    public float ObtenerTiempoTranscurrido()
    {
        return tiempoTranscurrido;
    }
}
