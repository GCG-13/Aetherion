using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 5f;

    [Header("Sistema de Vida")]
    public float vidaMaxima = 100f;
    public float vidaActual;
    public float regeneracionVida = 2f;
    public float tiempoInvulnerabilidad = 0.8f;

    [Header("Sistema de Stamina")]
    public float staminaMaxima = 100f;
    public float staminaActual;
    public float regeneracionStamina = 15f;
    public float costoDash = 25f;
    public float costoDobleSalto = 20f;
    public float costoHabilidadEspecial = 45f;

    [Header("Física")]
    public float fuerzaSalto = 10f;
    public float fuerzaRebote = 6f;
    public float longitudRaycast = 0.1f;
    public LayerMask capaSuelo;

    [Header("Ataque")]
    public float inicioActivoAtaque = 0.1f;
    public float finActivoAtaque = 0.35f;

    [Header("Habilidades")]
    public float fuerzaDobleSalto = 10f;
    public float fuerzaDash = 20f;
    public float duracionDash = 0.25f;
    public GameObject bolaFuegoPrefab;
    public Vector3 offsetBolaFuego = new Vector3(0.6f, 0f, 0f);
    public int danioFuego = 1;

    private static readonly int hashEnSuelo = Animator.StringToHash("ensuelo");
    private static readonly int hashRecibeDanio = Animator.StringToHash("recibeDanio");
    private static readonly int hashAtacando = Animator.StringToHash("Atacando");
    private static readonly int hashMuerto = Animator.StringToHash("muerto");
    private static readonly int hashMovement = Animator.StringToHash("movement");
    private static readonly int hashJumpState = Animator.StringToHash("jump");
    private static readonly int hashRunState = Animator.StringToHash("run");
    private static readonly int hashIdleState = Animator.StringToHash("idle");

    private bool enSuelo;
    private bool tocandoSuelo;
    private bool recibiendoDanio;
    private bool atacando;
    public bool muerto;
    private bool invulnerable;
    private float tiempoInvulnerableRestante;

    private Rigidbody2D rb;
    private BoxCollider2D rangoEspadaCollider;
    private Coroutine ventanaAtaque;
    private Coroutine dashCoroutine;
    private bool puedeDobleSalto;

    private CamaraController camara;
    private HUDController hud;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;

    public Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        Transform rangoEspada = transform.Find("RangoEspada");
        if (rangoEspada != null)
        {
            rangoEspadaCollider = rangoEspada.GetComponent<BoxCollider2D>();
        }

        camara = FindObjectOfType<CamaraController>();
        hud = FindObjectOfType<HUDController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            colorOriginal = spriteRenderer.color;
        }

        vidaActual = vidaMaxima;
        staminaActual = staminaMaxima;

        if (GameManager.instance != null)
        {
            GameManager.instance.posicionInicialJugador = transform.position;
        }
    }

    void Update()
    {
        if (!muerto)
        {
            ActualizarInvulnerabilidad();
            RegenerarStats();
            Movimiento();

            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);
            bool sueloPorRaycast = hit.collider != null;
            bool velocidadVerticalCero = Mathf.Abs(rb.velocity.y) < 0.1f;
            enSuelo = tocandoSuelo || (sueloPorRaycast && velocidadVerticalCero);

            if (enSuelo)
            {
                puedeDobleSalto = true;
                if (animator != null)
                {
                    animator.SetBool(hashJumpState, false);
                }
            }

            if (Input.GetKeyDown(KeyCode.Space) && !recibiendoDanio && !invulnerable)
            {
                if (enSuelo)
                {
                    rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse);
                    tocandoSuelo = false;
                    if (animator != null)
                    {
                        animator.SetBool(hashJumpState, true);
                    }
                }
                else if (puedeDobleSalto && staminaActual >= costoDobleSalto)
                {
                    staminaActual -= costoDobleSalto;
                    rb.AddForce(new Vector2(0f, fuerzaDobleSalto), ForceMode2D.Impulse);
                    puedeDobleSalto = false;
                    if (!atacando && animator != null)
                    {
                        StartCoroutine(ReproducirDobleSalto());
                    }
                }
            }

            if (Input.GetMouseButtonDown(0) && !atacando)
            {
                Atacando();
            }

            if (Input.GetKeyDown(KeyCode.Q) && staminaActual >= costoDash)
            {
                staminaActual -= costoDash;
                EjecutarDash();
            }

            if (Input.GetKeyDown(KeyCode.E) && staminaActual >= costoHabilidadEspecial)
            {
                staminaActual -= costoHabilidadEspecial;
                AtaqueFuego();
            }
        }

        animator.SetBool(hashEnSuelo, enSuelo);
        animator.SetBool(hashRecibeDanio, recibiendoDanio);
        animator.SetBool(hashAtacando, atacando);
        animator.SetBool(hashMuerto, muerto);
        if (animator != null && !enSuelo)
        {
            animator.SetBool(hashJumpState, true);
        }
    }

    private void ActualizarInvulnerabilidad()
    {
        if (invulnerable)
        {
            tiempoInvulnerableRestante -= Time.deltaTime;
            if (tiempoInvulnerableRestante <= 0f)
            {
                invulnerable = false;
                recibiendoDanio = false;
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = colorOriginal;
                }
            }
            else
            {
                if (spriteRenderer != null)
                {
                    float parpadeo = Mathf.PingPong(Time.time * 20f, 1f);
                    spriteRenderer.color = Color.Lerp(colorOriginal, new Color(1f, 1f, 1f, 0.3f), parpadeo);
                }
            }
        }
    }

    private void RegenerarStats()
    {
        if (vidaActual < vidaMaxima)
        {
            vidaActual = Mathf.Min(vidaMaxima, vidaActual + regeneracionVida * Time.deltaTime);
        }

        if (staminaActual < staminaMaxima)
        {
            staminaActual = Mathf.Min(staminaMaxima, staminaActual + regeneracionStamina * Time.deltaTime);
        }

        if (hud != null)
        {
            hud.ActualizarVida(vidaActual, vidaMaxima);
            hud.ActualizarStamina(staminaActual, staminaMaxima);
        }
    }
       
    public void Movimiento()
    {
        float velocidadX = Input.GetAxis("Horizontal") * Time.deltaTime * velocidad;

        animator.SetFloat("movement", velocidadX * velocidad);

        if (!EspadaActiva)
        {
            if (velocidadX < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            if (velocidadX > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }

        Vector3 posicion = transform.position;

        if (!recibiendoDanio)
            transform.position = new Vector3(velocidadX + posicion.x, posicion.y, posicion.z);
    }
    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if(!recibiendoDanio && !invulnerable)
        {
            recibiendoDanio = true;
            invulnerable = true;
            tiempoInvulnerableRestante = tiempoInvulnerabilidad;
            vidaActual -= cantDanio;
            if (vidaActual <= 0)
            {
                muerto = true;
                StartCoroutine(Respawn());
            }
            if (!muerto)
            {
                Vector2 rebote = new Vector2(transform.position.x - direccion.x, 0.2f).normalized;
                rb.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);
                StartCoroutine(DesactivarEstadoDanio());
            }
        }
    }

    public void RecibirDaño(float cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            muerto = true;
            StartCoroutine(Respawn());
        }
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    IEnumerator DesactivarEstadoDanio()
    {
        yield return new WaitForSeconds(0.3f);
        recibiendoDanio = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (EsSueloDesdeArriba(collision))
        {
            tocandoSuelo = true;
            puedeDobleSalto = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (EsSueloDesdeArriba(collision))
        {
            tocandoSuelo = false;
        }
    }

    private bool EsSueloDesdeArriba(Collision2D collision)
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

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(1f);

        if (EstadisticasPartida.Instancia != null)
        {
            EstadisticasPartida.Instancia.RegistrarMuerte();
        }

        Vector3 posicionRespawn = GameManager.instance != null ?
            GameManager.instance.ObtenerPosicionRespawn() : transform.position;

        transform.position = posicionRespawn;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (camara != null)
        {
            camara.Teleportar(posicionRespawn);
        }

        vidaActual = vidaMaxima;
        staminaActual = staminaMaxima;
        muerto = false;
        recibiendoDanio = false;
        atacando = false;
        puedeDobleSalto = true;
        enSuelo = false;
        tocandoSuelo = false;

        if (animator != null)
        {
            animator.SetBool(hashMuerto, false);
            animator.SetBool(hashAtacando, false);
            animator.SetBool(hashRecibeDanio, false);
            animator.SetFloat(hashMovement, 0f);
            animator.Play(hashIdleState);
        }

        DesactivarRangoEspada();
        if (ventanaAtaque != null)
        {
            StopCoroutine(ventanaAtaque);
            ventanaAtaque = null;
        }
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }
    }

    public void Atacando()
    {
        atacando = true;
        if (ventanaAtaque != null)
        {
            StopCoroutine(ventanaAtaque);
        }
        ventanaAtaque = StartCoroutine(VentanaRangoEspada());
    }

    public void DesactivaAtaque()
    {
        atacando = false;
        DesactivarRangoEspada();
        if (ventanaAtaque != null)
        {
            StopCoroutine(ventanaAtaque);
            ventanaAtaque = null;
        }
    }

    private bool EspadaActiva
    {
        get { return rangoEspadaCollider != null && rangoEspadaCollider.enabled; }
    }

    IEnumerator VentanaRangoEspada()
    {
        yield return new WaitForSeconds(inicioActivoAtaque);
        ActivarRangoEspada();
        yield return new WaitForSeconds(Mathf.Max(0f, finActivoAtaque - inicioActivoAtaque));
        DesactivarRangoEspada();
    }

    public void ActivarRangoEspada()
    {
        if (rangoEspadaCollider != null)
        {
            rangoEspadaCollider.enabled = true;
        }
    }

    public void DesactivarRangoEspada()
    {
        if (rangoEspadaCollider != null)
        {
            rangoEspadaCollider.enabled = false;
        }
    }

    private float DireccionHorizontal()
    {
        return transform.localScale.x >= 0f ? 1f : -1f;
    }

    private void EjecutarDash()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
        }
        dashCoroutine = StartCoroutine(Dash());
    }

    IEnumerator Dash()
    {
        float direccion = DireccionHorizontal();
        float tiempo = 0f;
        while (tiempo < duracionDash)
        {
            rb.velocity = new Vector2(direccion * fuerzaDash, 0f);
            if (animator != null)
            {
                animator.SetFloat(hashMovement, direccion * velocidad);
            }
            tiempo += Time.deltaTime;
            yield return null;
        }
        rb.velocity = new Vector2(0f, rb.velocity.y);
        if (animator != null)
        {
            animator.SetFloat(hashMovement, 0f);
        }
    }

    IEnumerator ReproducirDobleSalto()
    {
        bool moviendose = Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f;
        animator.CrossFade(moviendose ? hashRunState : hashIdleState, 0.05f);
        yield return new WaitForSeconds(0.08f);
        if (animator != null)
        {
            animator.Play(hashJumpState);
        }
    }

    private void AtaqueFuego()
    {
        Atacando();
        DispararBolaFuego();
    }

    private void DispararBolaFuego()
    {
        GameObject bola;
        if (bolaFuegoPrefab != null)
        {
            bola = Instantiate(bolaFuegoPrefab);
        }
        else
        {
            bola = CrearBolaFuegoRuntime();
        }

        Vector3 posicionMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        posicionMouse.z = 0f;
        Vector2 direccionMouse = (posicionMouse - transform.position).normalized;

        if (direccionMouse.x != 0f)
        {
            float nuevaEscalaX = direccionMouse.x > 0f ? 1f : -1f;
            transform.localScale = new Vector3(nuevaEscalaX, 1f, 1f);
        }

        bola.transform.position = transform.position + (Vector3)direccionMouse * 0.6f;

        Collider2D colisionBola = bola.GetComponent<Collider2D>();
        if (colisionBola != null)
        {
            foreach (Collider2D colisionJugador in GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(colisionBola, colisionJugador);
            }
        }

        BolaFuego script = bola.GetComponent<BolaFuego>();
        if (script != null)
        {
            script.direccion = direccionMouse;
            script.danio = danioFuego;
        }
    }

    private GameObject CrearBolaFuegoRuntime()
    {
        GameObject bola = new GameObject("BolaFuego");

        SpriteRenderer sr = bola.AddComponent<SpriteRenderer>();
        sr.sprite = ObtenerSpriteFuego();
        sr.sortingOrder = 5;

        Rigidbody2D rbBola = bola.AddComponent<Rigidbody2D>();
        rbBola.gravityScale = 0f;
        rbBola.freezeRotation = true;

        CircleCollider2D col = bola.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.35f;

        bola.AddComponent<BolaFuego>();
        return bola;
    }

    private static Sprite spriteFuego;

    private static Sprite ObtenerSpriteFuego()
    {
        if (spriteFuego != null)
        {
            return spriteFuego;
        }

        const int tam = 32;
        Texture2D textura = new Texture2D(tam, tam);
        Vector2 centro = new Vector2((tam - 1) / 2f, (tam - 1) / 2f);
        float radio = tam / 2f - 1f;
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float distancia = Vector2.Distance(new Vector2(x, y), centro);
                Color color = Color.clear;
                if (distancia <= radio)
                {
                    color = distancia > radio - 3f ? Color.yellow : Color.red;
                }
                textura.SetPixel(x, y, color);
            }
        }
        textura.filterMode = FilterMode.Bilinear;
        textura.Apply();
        spriteFuego = Sprite.Create(textura, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), tam);
        return spriteFuego;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }
}
