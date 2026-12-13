using UnityEngine;

public class TrampaMortal : MonoBehaviour
{
    public int danioFatal = 999;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcesarColision(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcesarColision(other.gameObject);
    }

    private void ProcesarColision(GameObject objeto)
    {
        PlayerController jugador = objeto.GetComponent<PlayerController>();
        if (jugador == null)
        {
            jugador = objeto.GetComponentInParent<PlayerController>();
        }

        if (jugador != null && !jugador.muerto)
        {
            jugador.RecibeDanio(transform.position, danioFatal);
        }
    }
}
