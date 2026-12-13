using UnityEngine;

public class JefeSeguidorFondo : MonoBehaviour
{
    [Header("Configuración de Seguimiento")]
    public Transform jugador;
    public float velocidadSuavizado = 3f;
    public Vector3 offset = new Vector3(0f, 5f, 10f);

    [Header("Efecto Flotante (Opcional)")]
    public float amplitudFlote = 0.5f;
    public float velocidadFlote = 2f;

    void Update()
    {
        if (jugador != null)
        {
            Vector3 posicionObjetivo = jugador.position + offset;

            float floteY = Mathf.Sin(Time.time * velocidadFlote) * amplitudFlote;
            posicionObjetivo.y += floteY;

            transform.position = Vector3.Lerp(transform.position, posicionObjetivo, velocidadSuavizado * Time.deltaTime);
        }
    }
}
