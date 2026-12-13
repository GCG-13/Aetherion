using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 5.0f;
    public float speed = 2.0f;
    public float fuerzaRebote = 6f;
    public int vida = 3;
    public bool spriteMiraALaIzquierda = true;
    public float margenPerdida = 1.25f;
    public float umbralDireccion = 0.2f;

    [Header("Balance de Daño")]
    public float dañoAlJugador = 12f;
    public bool especialConAcido = false;
    public EfectoAcido efectoAcido;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool enMovimiento;
    private bool muerto;
    private bool recibiendoDanio;
    private bool playerVivo;
    private bool persiguiendo;
    private float ultimaDireccion = 1f;
    private bool tieneParamEnMovimiento;
    private bool tieneParamMuerto;
    private Coroutine corutinaDanio;

    private static readonly int hashEnMovimiento = Animator.StringToHash("enMovimiento");
    private static readonly int hashMuerto = Animator.StringToHash("muerto");

    void Start()
    {
        playerVivo = true;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (rb != null)
        {
            rb.freezeRotation = true;
        }

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parametro in animator.parameters)
            {
                if (parametro.nameHash == hashEnMovimiento && parametro.type == AnimatorControllerParameterType.Bool)
                {
                    tieneParamEnMovimiento = true;
                }
                if (parametro.nameHash == hashMuerto && parametro.type == AnimatorControllerParameterType.Bool)
                {
                    tieneParamMuerto = true;
                }
            }
        }
    }

    void Update()
    {
        if (tieneParamEnMovimiento)
        {
            animator.SetBool(hashEnMovimiento, enMovimiento);
        }
        if (tieneParamMuerto)
        {
            animator.SetBool(hashMuerto, muerto);
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        if (muerto)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        if (!playerVivo || recibiendoDanio || player == null)
        {
            if (!recibiendoDanio)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
                enMovimiento = false;
            }
            return;
        }

        float distanciaJugador = Vector2.Distance(transform.position, player.position);
        float radioPerdida = detectionRadius * margenPerdida;

        if (!persiguiendo && distanciaJugador < detectionRadius)
        {
            persiguiendo = true;
        }
        else if (persiguiendo && distanciaJugador > radioPerdida)
        {
            persiguiendo = false;
        }

        if (persiguiendo)
        {
            float diferenciaX = player.position.x - transform.position.x;
            if (Mathf.Abs(diferenciaX) > umbralDireccion)
            {
                ultimaDireccion = Mathf.Sign(diferenciaX);
            }

            VoltearSprite(ultimaDireccion);
            rb.velocity = new Vector2(ultimaDireccion * speed, rb.velocity.y);
            enMovimiento = true;
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            enMovimiento = false;
        }
    }

    private void VoltearSprite(float direccion)
    {
        if (spriteRenderer == null || Mathf.Abs(direccion) < 0.1f)
        {
            return;
        }
        spriteRenderer.flipX = (direccion > 0f) == spriteMiraALaIzquierda;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector2 direccionDanio = new Vector2(transform.position.x, 0);
            PlayerController playerScript = collision.gameObject.GetComponent<PlayerController>();

            if (playerScript != null)
            {
                playerScript.RecibeDanio(direccionDanio, Mathf.RoundToInt(dañoAlJugador));
                playerVivo = !playerScript.muerto;

                if (especialConAcido && efectoAcido != null && !playerScript.muerto)
                {
                    efectoAcido.AplicarAcido(playerScript);
                }

                if (!playerVivo)
                {
                    enMovimiento = false;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Espada"))
        {
            Vector2 direccionDanio = new Vector2(collision.gameObject.transform.position.x, 0);

            RecibeDanio(direccionDanio, Mathf.RoundToInt(dañoAlJugador));
        }
    }

    public void RecibeDanio(Vector2 direccion, int cantDanio, float escalaRebote = 1f)
    {
        if (muerto)
        {
            return;
        }

        vida -= cantDanio;

        if (vida <= 0)
        {
            muerto = true;
            enMovimiento = false;
            recibiendoDanio = false;
            if (rb != null)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
            }

            if (EstadisticasPartida.Instancia != null)
            {
                EstadisticasPartida.Instancia.RegistrarEnemigoEliminado();
            }
            return;
        }

        recibiendoDanio = true;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            Vector2 rebote = new Vector2(transform.position.x - direccion.x, 0.2f).normalized;
            rb.AddForce(rebote * fuerzaRebote * escalaRebote, ForceMode2D.Impulse);
        }

        if (corutinaDanio != null)
        {
            StopCoroutine(corutinaDanio);
        }
        corutinaDanio = StartCoroutine(DesactivaDanio());
    }

    IEnumerator DesactivaDanio()
    {
        yield return new WaitForSeconds(0.4f);
        recibiendoDanio = false;
        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
