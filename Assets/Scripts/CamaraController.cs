using UnityEngine;

public class CamaraController : MonoBehaviour
{
    public Transform objetivo;
    public float smoothTime = 0.15f;
    public Vector3 desplazamiento;
    public bool seguimientoDirecto = false;
    public float zFijo = -10f;

    private Vector3 velocidadCamara;

    private void LateUpdate()
    {
        if (objetivo == null)
        {
            return;
        }

        Vector3 posicionDeseada = objetivo.position + desplazamiento;
        posicionDeseada.z = zFijo;

        if (seguimientoDirecto)
        {
            transform.position = posicionDeseada;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, posicionDeseada, ref velocidadCamara, smoothTime);
        }
    }

    public void Teleportar(Vector3 posicion)
    {
        Vector3 posicionCamara = posicion + desplazamiento;
        posicionCamara.z = zFijo;
        transform.position = posicionCamara;
        velocidadCamara = Vector3.zero;
    }
}
