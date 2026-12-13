using System.Collections;
using UnityEngine;

public class BolaFuego : MonoBehaviour
{
    public float velocidad = 12f;
    public int danio = 1;
    public float vidaUtil = 3f;
    [Header("Impacto")]
    public float empujeEnemigo = 0.35f;
    public Vector2 direccion = Vector2.right;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D colision;
    private Vector3 escalaBase;
    private float tiempoVida;
    private float tiempoFlicker;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        escalaBase = transform.localScale;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colision = GetComponent<Collider2D>();
        if (colision != null)
        {
            colision.enabled = false;
            StartCoroutine(ActivarColision());
        }
        if (rb != null)
        {
            rb.velocity = direccion.normalized * velocidad;
        }
    }

    IEnumerator ActivarColision()
    {
        yield return new WaitForSeconds(0.08f);
        if (colision != null)
        {
            colision.enabled = true;
        }
    }

    void Update()
    {
        tiempoVida += Time.deltaTime;
        if (tiempoVida >= vidaUtil)
        {
            Destroy(gameObject);
            return;
        }

        if (animator == null)
        {
            tiempoFlicker += Time.deltaTime;
            float pulso = 1f + Mathf.Sin(tiempoFlicker * 18f) * 0.15f;
            transform.localScale = escalaBase * pulso;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            return;
        }

        EnemyController enemigo = other.GetComponent<EnemyController>();
        if (enemigo == null)
        {
            enemigo = other.GetComponentInParent<EnemyController>();
        }
        if (enemigo != null)
        {
            enemigo.RecibeDanio(direccion, danio, empujeEnemigo);
            Destroy(gameObject);
            return;
        }

        FantasmaAtaque fantasma = other.GetComponent<FantasmaAtaque>();
        if (fantasma == null)
        {
            fantasma = other.GetComponentInParent<FantasmaAtaque>();
        }
        if (fantasma != null)
        {
            fantasma.RecibirDaño(danio * 20f);
            Destroy(gameObject);
            return;
        }

        CorazonMorado corazonMorado = other.GetComponent<CorazonMorado>();
        if (corazonMorado == null)
        {
            corazonMorado = other.GetComponentInParent<CorazonMorado>();
        }
        if (corazonMorado != null)
        {
            corazonMorado.RecibirDanioFuego(danio * 10f);
            Destroy(gameObject);
            return;
        }

        FinalNivel corazonFinal = other.GetComponent<FinalNivel>();
        if (corazonFinal == null)
        {
            corazonFinal = other.GetComponentInParent<FinalNivel>();
        }
        if (corazonFinal != null)
        {
            corazonFinal.RecibirDanioFuego(danio * 20f);
            Destroy(gameObject);
            return;
        }

        MinionDestructible minion = other.GetComponent<MinionDestructible>();
        if (minion == null)
        {
            minion = other.GetComponentInParent<MinionDestructible>();
        }
        if (minion != null)
        {
            minion.RecibirDaño(20f);
            Destroy(gameObject);
            return;
        }

        if (other.isTrigger)
        {
            return;
        }

        Destroy(gameObject);
    }
}
