using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TemporizadorNivel2 : MonoBehaviour
{
    public static TemporizadorNivel2 Instancia { get; private set; }

    [Header("Temporizador")]
    [Tooltip("Duración total en segundos (300 = 5:00)")]
    public float duracion = 300f;
    public bool activo = false;

    [Header("UI (se crea sola si textoTemporizador está vacío)")]
    public TMP_Text textoTemporizador;
    public MenuInicioAetherion menuInicio;

    [Header("Apariencia del texto automático")]
    public Color colorTexto = Color.red;
    public float tamanoFuente = 44f;
    [Tooltip("Posición anclada en pantalla (0-1). Arriba-derecha por defecto")]
    public Vector2 posicionAnclada = new Vector2(0.88f, 0.93f);

    private float restante;
    private GameObject canvasAuto;

    void Awake()
    {
        Instancia = this;
        restante = duracion;

        if (menuInicio == null)
        {
            menuInicio = FindObjectOfType<MenuInicioAetherion>();
        }

        if (textoTemporizador == null)
        {
            CrearTextoAuto();
        }

        OcultarUI();
    }

    void Update()
    {
        if (!activo)
        {
            return;
        }

        restante -= Time.deltaTime;

        if (restante <= 0f)
        {
            restante = 0f;
            activo = false;
            ActualizarTexto();
            Derrota();
            return;
        }

        ActualizarTexto();
    }

    public void Activar()
    {
        if (activo)
        {
            return;
        }

        restante = duracion;
        activo = true;
        MostrarUI();
        OcultarCronometroPrincipal();
        ActualizarTexto();
        Debug.Log("[TemporizadorNivel2] Temporizador activado: 5:00");
    }

    public static void ActivarTemporizador()
    {
        TemporizadorNivel2 t = Instancia;
        if (t == null)
        {
            foreach (TemporizadorNivel2 candidato in Resources.FindObjectsOfTypeAll<TemporizadorNivel2>())
            {
                if (candidato.gameObject.scene.IsValid())
                {
                    t = candidato;
                    break;
                }
            }
        }
        if (t != null)
        {
            t.Activar();
        }
        else
        {
            Debug.LogWarning("[TemporizadorNivel2] No se encontró TemporizadorNivel2 en la escena");
        }
    }

    void OcultarCronometroPrincipal()
    {
        CronometroPartida cronometro = FindObjectOfType<CronometroPartida>();
        if (cronometro != null)
        {
            cronometro.OcultarVisual();
        }
    }

    void Derrota()
    {
        Time.timeScale = 0f;
        if (menuInicio != null)
        {
            menuInicio.MostrarDerrota();
        }
    }

    public void Reiniciar()
    {
        restante = duracion;
        activo = false;
        OcultarUI();
    }

    void MostrarUI()
    {
        if (canvasAuto != null)
        {
            canvasAuto.SetActive(true);
        }
        if (textoTemporizador != null)
        {
            textoTemporizador.enabled = true;
        }
    }

    void OcultarUI()
    {
        if (canvasAuto != null)
        {
            canvasAuto.SetActive(false);
        }
        if (textoTemporizador != null)
        {
            textoTemporizador.enabled = false;
        }
    }

    void ActualizarTexto()
    {
        if (textoTemporizador == null)
        {
            return;
        }

        int totalSegundos = Mathf.Max(0, Mathf.CeilToInt(restante));
        int minutos = totalSegundos / 60;
        int segundos = totalSegundos % 60;
        textoTemporizador.text = $"{minutos:0}:{segundos:00}";
    }

    void CrearTextoAuto()
    {
        canvasAuto = new GameObject("CanvasTemporizador", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasAuto.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 95;

        CanvasScaler scaler = canvasAuto.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject textoGO = new GameObject("TextoTemporizador", typeof(RectTransform));
        textoGO.transform.SetParent(canvasAuto.transform, false);

        textoTemporizador = textoGO.AddComponent<TextMeshProUGUI>();
        textoTemporizador.font = TMP_Settings.defaultFontAsset;
        textoTemporizador.fontSize = tamanoFuente;
        textoTemporizador.color = colorTexto;
        textoTemporizador.alignment = TextAlignmentOptions.Center;
        textoTemporizador.raycastTarget = false;

        RectTransform rt = textoTemporizador.GetComponent<RectTransform>();
        rt.anchorMin = posicionAnclada;
        rt.anchorMax = posicionAnclada;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400f, 80f);
        rt.anchoredPosition = Vector2.zero;

        ActualizarTexto();
    }
}
