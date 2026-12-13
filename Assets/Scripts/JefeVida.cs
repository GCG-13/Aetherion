using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JefeVida : MonoBehaviour
{
    public static JefeVida Instancia { get; private set; }

    private static float danioPendiente;

    [Header("Vida del Jefe")]
    public float vidaMaxima = 1000f;
    public float vidaActual;

    [Header("Barra de Vida (se crea sola, abajo-centro)")]
    public Vector2 tamanoBarra = new Vector2(420f, 22f);
    public float offsetVerticalBarra = 40f;
    public float grosorBorde = 5f;
    public float grosorFondo = 3f;
    public Color colorDegradadoOscuro = new Color(0.30f, 0.05f, 0.50f);
    public Color colorDegradadoClaras = new Color(0.95f, 0.20f, 0.75f);
    public Color colorBorde = new Color(0.07f, 0.02f, 0.12f);
    public Color colorFondo = new Color(0.10f, 0.04f, 0.16f, 0.9f);

    [Header("Etiqueta de la barra")]
    public string textoNombreJefe = "JEFE";
    public Color colorTextoJefe = new Color(1f, 0.85f, 1f, 0.9f);
    public float tamanoFuenteJefe = 16f;

    private Image imagenRelleno;
    private RectTransform marcoRect;
    private GameObject canvasBarra;
    private bool derrotado;
    private Coroutine pulsoCoroutine;

    void Awake()
    {
        Instancia = this;
        vidaActual = Mathf.Max(0f, vidaMaxima - danioPendiente);
        danioPendiente = 0f;

        CrearBarraVida();
        ActualizarBarra();

        Debug.Log($"[JefeVida] Jefe activado. Vida: {vidaActual}/{vidaMaxima}");
        TemporizadorNivel2.ActivarTemporizador();

        if (vidaActual <= 0f)
        {
            Derrotar();
        }
    }

    public static void RegistrarDanioPendiente(float cantidad)
    {
        danioPendiente += cantidad;
    }

    public static void ReiniciarDanioPendiente()
    {
        danioPendiente = 0f;
    }

    public void RecibirDanio(float cantidad)
    {
        if (derrotado)
        {
            return;
        }

        vidaActual = Mathf.Max(0f, vidaActual - cantidad);
        ActualizarBarra();
        PulsoBarra();

        if (vidaActual <= 0f)
        {
            Derrotar();
        }
    }

    void Derrotar()
    {
        derrotado = true;
        Debug.Log("[JefeVida] JEFE DESTRUIDO (vida = 0). El corazón final ya puede ser destruido.");

        if (canvasBarra != null)
        {
            canvasBarra.SetActive(false);
        }

        gameObject.SetActive(false);
    }

    void CrearBarraVida()
    {
        canvasBarra = new GameObject("CanvasBarraJefe", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        Canvas canvas = canvasBarra.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;

        CanvasScaler scaler = canvasBarra.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        Vector2 tamanoMarco = tamanoBarra + Vector2.one * (grosorBorde * 2f);

        GameObject marcoGO = new GameObject("MarcoBarraJefe", typeof(RectTransform));
        marcoGO.transform.SetParent(canvasBarra.transform, false);
        Image marco = marcoGO.AddComponent<Image>();
        marco.color = colorBorde;
        marco.raycastTarget = false;

        RectTransform rtMarco = marcoGO.GetComponent<RectTransform>();
        marcoRect = rtMarco;
        rtMarco.anchorMin = new Vector2(0.5f, 0f);
        rtMarco.anchorMax = new Vector2(0.5f, 0f);
        rtMarco.pivot = new Vector2(0.5f, 0f);
        rtMarco.anchoredPosition = new Vector2(0f, offsetVerticalBarra);
        rtMarco.sizeDelta = tamanoMarco;

        GameObject fondoGO = new GameObject("FondoBarraJefe", typeof(RectTransform));
        fondoGO.transform.SetParent(marcoGO.transform, false);
        Image fondo = fondoGO.AddComponent<Image>();
        fondo.color = colorFondo;
        fondo.raycastTarget = false;

        RectTransform rtFondo = fondoGO.GetComponent<RectTransform>();
        rtFondo.anchorMin = Vector2.zero;
        rtFondo.anchorMax = Vector2.one;
        rtFondo.offsetMin = new Vector2(grosorBorde, grosorBorde);
        rtFondo.offsetMax = new Vector2(-grosorBorde, -grosorBorde);

        GameObject rellenoGO = new GameObject("RellenoBarraJefe", typeof(RectTransform));
        rellenoGO.transform.SetParent(fondoGO.transform, false);
        imagenRelleno = rellenoGO.AddComponent<Image>();
        imagenRelleno.sprite = CrearSpriteDegradado();
        imagenRelleno.type = Image.Type.Filled;
        imagenRelleno.fillMethod = Image.FillMethod.Horizontal;
        imagenRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;
        imagenRelleno.preserveAspect = false;
        imagenRelleno.raycastTarget = false;

        RectTransform rtRelleno = rellenoGO.GetComponent<RectTransform>();
        rtRelleno.anchorMin = Vector2.zero;
        rtRelleno.anchorMax = Vector2.one;
        rtRelleno.offsetMin = new Vector2(grosorFondo, grosorFondo);
        rtRelleno.offsetMax = new Vector2(-grosorFondo, -grosorFondo);

        GameObject textoGO = new GameObject("TextoJefe", typeof(RectTransform));
        textoGO.transform.SetParent(marcoGO.transform, false);
        TextMeshProUGUI texto = textoGO.AddComponent<TextMeshProUGUI>();
        texto.font = TMP_Settings.defaultFontAsset;
        texto.text = textoNombreJefe;
        texto.fontSize = tamanoFuenteJefe;
        texto.color = colorTextoJefe;
        texto.alignment = TextAlignmentOptions.Center;
        texto.fontStyle = FontStyles.Bold;
        texto.raycastTarget = false;

        RectTransform rtTexto = textoGO.GetComponent<RectTransform>();
        rtTexto.anchorMin = Vector2.zero;
        rtTexto.anchorMax = Vector2.one;
        rtTexto.offsetMin = Vector2.zero;
        rtTexto.offsetMax = Vector2.zero;
    }

    Sprite CrearSpriteDegradado()
    {
        const int ancho = 128;
        Texture2D textura = new Texture2D(ancho, 1, TextureFormat.RGBA32, false);
        for (int x = 0; x < ancho; x++)
        {
            float t = x / (float)(ancho - 1);
            textura.SetPixel(x, 0, Color.Lerp(colorDegradadoOscuro, colorDegradadoClaras, t));
        }
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, ancho, 1f), new Vector2(0.5f, 0.5f), ancho);
    }

    void ActualizarBarra()
    {
        if (imagenRelleno != null)
        {
            imagenRelleno.fillAmount = vidaMaxima > 0f ? Mathf.Clamp01(vidaActual / vidaMaxima) : 0f;
        }
    }

    void PulsoBarra()
    {
        if (marcoRect == null)
        {
            return;
        }
        if (pulsoCoroutine != null)
        {
            StopCoroutine(pulsoCoroutine);
        }
        pulsoCoroutine = StartCoroutine(RutinaPulso());
    }

    IEnumerator RutinaPulso()
    {
        marcoRect.localScale = Vector3.one * 1.07f;
        yield return new WaitForSeconds(0.12f);
        if (marcoRect != null)
        {
            marcoRect.localScale = Vector3.one;
        }
    }
}
