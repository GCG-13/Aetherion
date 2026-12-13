using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    public enum EjeMovimiento { Horizontal, Vertical }
    public EjeMovimiento eje = EjeMovimiento.Horizontal;

    public float distancia = 5f;
    public float velocidad = 2f;

    private Vector2 posicionInicial;
    private Vector2 posicionObjetivo;
    private Rigidbody2D rbPlataforma;
    private Vector2 ultimaPosicion;
    private Vector2 desplazamientoFrame;
    private bool moviendoHaciaObjetivo = true;

    void Start()
    {
        posicionInicial = transform.position;
        if (eje == EjeMovimiento.Horizontal)
        {
            posicionObjetivo = posicionInicial + new Vector2(distancia, 0f);
        }
        else
        {
            posicionObjetivo = posicionInicial + new Vector2(0f, distancia);
        }

        rbPlataforma = GetComponent<Rigidbody2D>();
        if (rbPlataforma == null)
        {
            rbPlataforma = gameObject.AddComponent<Rigidbody2D>();
        }
        rbPlataforma.bodyType = RigidbodyType2D.Kinematic;
        rbPlataforma.simulated = true;
        ultimaPosicion = rbPlataforma.position;
    }

    void FixedUpdate()
    {
        Vector2 destinoActual = moviendoHaciaObjetivo ? posicionObjetivo : posicionInicial;
        Vector2 nuevaPosicion = Vector2.MoveTowards(rbPlataforma.position, destinoActual, velocidad * Time.fixedDeltaTime);

        desplazamientoFrame = nuevaPosicion - ultimaPosicion;

        rbPlataforma.MovePosition(nuevaPosicion);
        ultimaPosicion = nuevaPosicion;

        if (Vector2.Distance(rbPlataforma.position, destinoActual) < 0.05f)
        {
            moviendoHaciaObjetivo = !moviendoHaciaObjetivo;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rbJugador = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rbJugador != null)
            {
                if (EsJugadorArriba(collision))
                {
                    rbJugador.MovePosition(rbJugador.position + desplazamientoFrame);
                }
            }
        }
    }

    private bool EsJugadorArriba(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                return true;
            }
        }
        return false;
    }
}
