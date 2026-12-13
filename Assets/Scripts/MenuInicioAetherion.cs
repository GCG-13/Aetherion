using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuInicioAetherion : MonoBehaviour
{
    [Header("Pantallas / Modales")]
    public GameObject panelInicio;
    public GameObject modalControles;
    public GameObject modalVictoria;

    [Header("Botones")]
    public Button botonPlay;
    public Button botonControles;
    public Button botonCerrarModal;
    public Button botonEmpezarDeNuevo;

    [Header("Conexión con el Juego")]
    public CronometroPartida cronometro;

    [Header("Texto del Modal (Usa Legacy o TMP)")]
    public Text textoInfoControlesClasico;
    public TMP_Text textoInfoControlesTMP;

    [Header("Texto de Victoria (Usa Legacy o TMP)")]
    public Text textoTiempoClasico;
    public TMP_Text textoTiempoTMP;
    public Text textoMuertesClasico;
    public TMP_Text textoMuertesTMP;
    public Text textoEnemigosClasico;
    public TMP_Text textoEnemigosTMP;
    public Text textoEvaluacionClasico;
    public TMP_Text textoEvaluacionTMP;

    [TextArea(8, 15)]
    public string contenidoControles =
        "CONTROLES DE KAELEN\n" +
        "• A / D: Moverse de izquierda a derecha\n" +
        "• Espacio: Saltar | Doble Espacio: Doble salto\n" +
        "• S (en plataformas): Bajar por plataformas\n" +
        "• Clic Izquierdo: Ataque a corta distancia\n" +
        "• E: Habilidad especial (Bola de fuego)\n" +
        "• Q: Dash\n\n" +
        "VIDA, STAMINA Y OBJETIVO\n" +
        "• Vida y Stamina: Administra tu energía para esquivar y atacar\n" +
        "• Objetivo: Cruzar las plataformas, tocar la bandera y sobrevivir al jefe";

    private bool partidaIniciada = false;

    void Awake()
    {
        if (textoInfoControlesClasico != null && !string.IsNullOrWhiteSpace(contenidoControles))
        {
            textoInfoControlesClasico.text = contenidoControles;
        }

        if (textoInfoControlesTMP != null && !string.IsNullOrWhiteSpace(contenidoControles))
        {
            textoInfoControlesTMP.text = contenidoControles;
        }

        if (botonPlay != null)
        {
            botonPlay.onClick.AddListener(IniciarPartida);
        }

        if (botonControles != null)
        {
            botonControles.onClick.AddListener(AbrirModalControles);
        }

        if (botonCerrarModal != null)
        {
            botonCerrarModal.onClick.AddListener(CerrarModalControles);
        }

        if (botonEmpezarDeNuevo != null)
        {
            botonEmpezarDeNuevo.onClick.AddListener(EmpezarDeNuevo);
        }
    }

    void Start()
    {
        partidaIniciada = false;
        Time.timeScale = 0f;

        if (panelInicio != null)
        {
            panelInicio.SetActive(true);
        }

        if (modalControles != null)
        {
            modalControles.SetActive(false);
        }

        if (modalVictoria != null)
        {
            modalVictoria.SetActive(false);
        }

        if (cronometro != null)
        {
            cronometro.cronometroActivo = false;
        }

        if (EstadisticasPartida.Instancia != null)
        {
            EstadisticasPartida.Instancia.ReiniciarEstadisticas();
        }

        if (TemporizadorNivel2.Instancia != null)
        {
            TemporizadorNivel2.Instancia.Reiniciar();
        }
    }

    public void AbrirModalControles()
    {
        if (modalControles != null)
        {
            modalControles.SetActive(true);
        }
    }

    public void CerrarModalControles()
    {
        if (modalControles != null)
        {
            modalControles.SetActive(false);
        }
    }

    public void IniciarPartida()
    {
        if (partidaIniciada) return;
        partidaIniciada = true;

        if (modalControles != null)
        {
            modalControles.SetActive(false);
        }

        if (panelInicio != null)
        {
            panelInicio.SetActive(false);
        }

        Time.timeScale = 1f;

        if (cronometro != null)
        {
            cronometro.ReiniciarCronometro();
        }

        if (EstadisticasPartida.Instancia != null)
        {
            EstadisticasPartida.Instancia.ReiniciarEstadisticas();
        }

        if (TemporizadorNivel2.Instancia != null)
        {
            TemporizadorNivel2.Instancia.Reiniciar();
        }

        JefeVida.ReiniciarDanioPendiente();
    }

    public void MostrarVictoria()
    {
        MostrarResultado(false);
    }

    public void MostrarDerrota()
    {
        MostrarResultado(true);
    }

    void MostrarResultado(bool esDerrota)
    {
        if (modalVictoria != null)
        {
            modalVictoria.SetActive(true);
        }

        string mensajeResultado = esDerrota
            ? "¡Perdiste! Se acabó el tiempo, más suerte para la próxima."
            : null;

        if (EstadisticasPartida.Instancia != null && cronometro != null)
        {
            float tiempoTranscurrido = cronometro.ObtenerTiempoTranscurrido();
            int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
            int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
            int centesimas = Mathf.FloorToInt((tiempoTranscurrido * 100f) % 100f);
            string formatoTiempo = $"{minutos:00}:{segundos:00}.{centesimas:00}";

            string textoMuertes = $"Muertes: {EstadisticasPartida.Instancia.Muertes}";
            string textoEnemigos = $"Enemigos eliminados: {EstadisticasPartida.Instancia.EnemigosEliminados}";
            string evaluacion = mensajeResultado ?? EstadisticasPartida.Instancia.ObtenerEvaluacion(tiempoTranscurrido);

            if (textoTiempoClasico != null) textoTiempoClasico.text = formatoTiempo;
            if (textoTiempoTMP != null) textoTiempoTMP.text = formatoTiempo;

            if (textoMuertesClasico != null) textoMuertesClasico.text = textoMuertes;
            if (textoMuertesTMP != null) textoMuertesTMP.text = textoMuertes;

            if (textoEnemigosClasico != null) textoEnemigosClasico.text = textoEnemigos;
            if (textoEnemigosTMP != null) textoEnemigosTMP.text = textoEnemigos;

            if (textoEvaluacionClasico != null) textoEvaluacionClasico.text = evaluacion;
            if (textoEvaluacionTMP != null) textoEvaluacionTMP.text = evaluacion;
        }
        else if (mensajeResultado != null)
        {
            if (textoEvaluacionClasico != null) textoEvaluacionClasico.text = mensajeResultado;
            if (textoEvaluacionTMP != null) textoEvaluacionTMP.text = mensajeResultado;
        }
    }

    public void EmpezarDeNuevo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
