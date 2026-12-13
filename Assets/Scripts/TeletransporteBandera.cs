using UnityEngine;

public class TeletransporteBandera : MonoBehaviour
{
    [Header("Destino y Jefe")]
    public Transform puntoDestino;
    public GameObject objetoJefe;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (puntoDestino != null)
            {
                collision.transform.position = puntoDestino.position;

                Rigidbody2D rbPlayer = collision.GetComponent<Rigidbody2D>();
                if (rbPlayer != null)
                {
                    rbPlayer.velocity = Vector2.zero;
                }
            }

            if (objetoJefe != null)
            {
                objetoJefe.SetActive(true);
            }
        }
    }
}
