using System;
using UnityEngine;

public class EstadisticasPartida : MonoBehaviour
{
    public static EstadisticasPartida Instancia { get; private set; }

    [Header("Contadores de la partida")]
    [SerializeField] private int muertes;
    [SerializeField] private int enemigosEliminados;

    public int Muertes => muertes;
    public int EnemigosEliminados => enemigosEliminados;

    public event Action OnEstadisticasCambiadas;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    public void RegistrarMuerte()
    {
        muertes++;
        OnEstadisticasCambiadas?.Invoke();
    }

    public void RegistrarEnemigoEliminado(int cantidad = 1)
    {
        if (cantidad <= 0) return;
        enemigosEliminados += cantidad;
        OnEstadisticasCambiadas?.Invoke();
    }

    public void ReiniciarEstadisticas()
    {
        muertes = 0;
        enemigosEliminados = 0;
        OnEstadisticasCambiadas?.Invoke();
    }

    public string ObtenerEvaluacion(float tiempoSegundos)
    {
        if (muertes == 0 && tiempoSegundos <= 120f)
        {
            return "Desempeño excelente: victoria limpia y rápida.";
        }

        if (muertes <= 2 && tiempoSegundos <= 240f)
        {
            return "Buen desempeño: completaste el nivel con buen ritmo.";
        }

        if (muertes <= 5)
        {
            return "Desempeño aceptable: superaste las caídas y avanzaste.";
        }

        return "Desempeño por mejorar: costó trabajo, pero lograste terminar.";
    }
}