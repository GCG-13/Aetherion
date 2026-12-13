using UnityEngine;

public class TeletransporteEnemigoTrampa : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!string.IsNullOrEmpty(collision.tag) && collision.CompareTag("Enemy"))
        {
            GameObject[] checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");

            if (checkpoints.Length > 0)
            {
                GameObject arbolMasCercano = checkpoints[0];
                float distanciaMinima = Vector2.Distance(collision.transform.position, arbolMasCercano.transform.position);

                foreach (GameObject cp in checkpoints)
                {
                    float distancia = Vector2.Distance(collision.transform.position, cp.transform.position);
                    if (distancia < distanciaMinima)
                    {
                        distanciaMinima = distancia;
                        arbolMasCercano = cp;
                    }
                }

                collision.transform.position = arbolMasCercano.transform.position + Vector3.up * 2f;

                Rigidbody2D rbEnemigo = collision.GetComponent<Rigidbody2D>();
                if (rbEnemigo != null)
                {
                    rbEnemigo.velocity = Vector2.zero;
                }
            }
        }
    }
}
