using UnityEngine;

public class ArbolEmboscada : MonoBehaviour
{
    [Header("Configuración de Emboscada")]
    public Collider2D plataformaCollider;
    private bool activado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !activado)
        {
            activado = true;
            ActivarTrampa();
        }
    }

    void ActivarTrampa()
    {
        if (plataformaCollider != null)
        {
            plataformaCollider.isTrigger = true;
        }
        else
        {
            Debug.LogWarning("Falta asignar el Collider de la plataforma en el Inspector del árbol.");
        }
    }
}
