using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    public float speed = 7f;
    public float jumpHeight = 8f;
    private float movement;

    private Animator anim;
    private Rigidbody2D rb;
    [HideInInspector] public bool isGround;

    [Header("Mobile Controls")]
    public float mobileMovement = 0f;  // Input desde botones UI (público para debug)
    public bool useMobileControls = true; // Activar controles táctiles


    public Transform groundCheckPoint;
    public float groundCheckRadius = 0.2f;
    public LayerMask  whatIsGround;

    [Header("Attack")]
    public Transform attackPoint;       // Punto desde donde sale el ataque
    public float attackRadius = 0.5f;   // Radio del ataque
    public LayerMask whatIsEnemy;       // Capa de enemigos

    public int jumpCount = 2;
    private int totalJumps;

    private bool facing_right ;

    // Start is called before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = 0f;
        isGround= true;
        facing_right = true;
        totalJumps = jumpCount;
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        Debug.Log("Player Script Started. Rigidbody found: " + (rb != null));
        anim = this.gameObject.GetComponent<Animator>();
        
        if (groundCheckPoint == null)
        {
            Debug.LogError("CRITICAL ERROR: 'Ground Check Point' is not assigned in the Inspector! Please drag the GroundCheck object to the Player script.");
        }
    }

    // Campos de depuración eliminados (no usados)

    // Update is called once per frame
    void Update()
    {
        // === DEBUG: Detectar cualquier tecla ===
        if (Input.anyKeyDown)
        {
            Debug.Log("Alguna tecla presionada");
        }
        
        // === MOVIMIENTO ===
        float keyboardInput = Input.GetAxisRaw("Horizontal");
        
        // Debug de movimiento
        if (Mathf.Abs(keyboardInput) > 0.01f)
        {
            Debug.Log("Teclado horizontal: " + keyboardInput);
        }
        
        // Combinar inputs
        if (Mathf.Abs(keyboardInput) > 0.1f)
        {
            movement = keyboardInput;
        }
        else if (Mathf.Abs(mobileMovement) > 0.1f)
        {
            movement = mobileMovement;
        }
        else
        {
            movement = 0f;
        }
        
        // === SALTO ===
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("ESPACIO presionado");
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("W presionado");
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("FLECHA ARRIBA presionada");
            Jump();
        }
        
        // === ATAQUE ===
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("K presionado");
            PlayAttackAnimation();
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("J presionado");
            PlayAttackAnimation();
        }

        // --- SOLUCIÓN DEFINITIVA PARA TOUCHPAD ---
        // Eliminamos IsPointerOverUI() para los clics del mouse para que sea infalible
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            Debug.Log("Ataque por clic de mouse/touchpad forzado");
            PlayAttackAnimation();
        }

        // Ground Check Logic
        Collider2D collInfo = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, whatIsGround);
        if (collInfo != null)
        {
            isGround = true;
            totalJumps = jumpCount; // Reset jumps when touching ground
            anim.SetBool("Jump", false); // Desactivar animación de salto al tocar suelo
        }
        else
        {
            isGround = false;
        }

        Flip();

        // Animación de correr
        if (Mathf.Abs(movement) > 0.1f)
        {
            anim.SetFloat("Run", 1f);
        }
        else
        {
            anim.SetFloat("Run", 0f);
        }
    }

    private void FixedUpdate()
    {
        // Apply Horizontal Movement using Velocity
        rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocity.y);
    }

    void Flip()
    {
        // Flip to Left
        if(movement < 0f && facing_right == true)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facing_right = false;
        }
        // Flip to Right
        else if(movement > 0f && facing_right == false)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facing_right = true;
        }
    }
    void PlayAttackAnimation()
    {
        int attack_Index =  Random.Range(0,2);

        if (attack_Index == 0)
        {
             anim.SetTrigger("Attack");
        }
        else 
        {
             anim.SetTrigger("Attack1");
        }

        // Aplicar daño a los enemigos cercanos
        PerformAttackHit();
    }

    void PerformAttackHit()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("AttackPoint no está asignado en el Player.");
            return;
        }

        // Detectar TODOS los colliders en el radio (sin filtrar por layer)
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius);
        
        int enemiesHit = 0;
        foreach (Collider2D hit in hits)
        {
            // Verificar si es enemigo por componente O por tag
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeHit(1);
                enemiesHit++;
                Debug.Log("Golpeando enemigo: " + hit.name);
            }
            else if (hit.CompareTag("Enemy"))
            {
                Destroy(hit.gameObject);
                enemiesHit++;
                Debug.Log("Destruyendo enemigo por tag: " + hit.name);
            }
        }
        
        if (enemiesHit == 0)
        {
            Debug.Log("Ataque: ningún enemigo en rango (radio: " + attackRadius + ")");
        }
    }
    
    public void Hurt()
    {
        if (anim != null)
        {
            anim.SetTrigger("Hurt");
        }
    }

    void Jump()
    {
        // Versión aún más simple: siempre salta cuando se pulsa el botón (para depurar)
        if (rb != null)
        {
            Debug.Log("Jump() ejecutado. isGround=" + isGround + ", Velocidad Y antes: " + rb.linearVelocityY);

            anim.SetBool("Jump", true);

            // Asignamos una nueva velocidad vertical hacia arriba
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
        }
        else
        {
            Debug.Log("Jump() llamado pero rb es null");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            totalJumps = jumpCount;
            anim.SetBool("Jump", false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }

    // ============== MÉTODOS PARA BOTONES UI ==============
    
    // Llamar desde botón izquierda (OnPointerDown)
    public void MoveLeft()
    {
        mobileMovement = -1f;
        Debug.Log("MoveLeft llamado - mobileMovement = " + mobileMovement);
    }
    
    // Llamar desde botón derecha (OnPointerDown)
    public void MoveRight()
    {
        mobileMovement = 1f;
        Debug.Log("MoveRight llamado - mobileMovement = " + mobileMovement);
    }
    
    // Llamar cuando se suelta el botón (OnPointerUp)
    public void StopMoving()
    {
        mobileMovement = 0f;
        Debug.Log("StopMoving llamado");
    }
    
    // Establecer movimiento directo (para joystick)
    public void SetMovement(float value)
    {
        mobileMovement = value;
    }
    
    // Llamar desde botón de salto
    public void JumpButton()
    {
        Debug.Log("JumpButton llamado");
        Jump();
    }
    
    // Llamar desde botón de ataque
    public void AttackButton()
    {
        Debug.Log("AttackButton llamado");
        PlayAttackAnimation();
    }
    
    // Verificar si el mouse está sobre un elemento UI
    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}