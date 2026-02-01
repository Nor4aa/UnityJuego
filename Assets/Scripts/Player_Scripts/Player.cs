using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 7f;
    public float jumpHeight = 8f;
    private float movement;

    private Animator anim;
    private Rigidbody2D rb;
     [HideInInspector] public bool isGround;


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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        movement = Input.GetAxis("Horizontal");

        // Ground Check Logic
        Collider2D collInfo = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, whatIsGround);
        if (collInfo != null)
        {
            isGround = true;
            totalJumps = jumpCount; // Reset jumps when touching ground
        }
        else
        {
            isGround = false;
        }

        // Check for Jump Input
        if (Input.GetButtonDown("Jump"))
        {
            Debug.Log("Botón Jump pulsado");
            Jump();
        }
        
        Flip();

        if (Mathf.Abs(movement) > 0f)
        {
            anim.SetFloat("Run", 1f);
        }
        else if (movement < 0.1f)
        {
            anim.SetFloat("Run", 0f);
        }

        if (Input.GetMouseButtonDown(0))
        {
            PlayAttackAnimation();
        }
        if (Input.GetMouseButtonDown(1))
        {
            // Botón derecho: forzar animación de Hurt para pruebas
            anim.SetTrigger("Hurt");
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

        // Detectar todos los colliders en el radio del ataque
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
        Debug.Log("PerformAttackHit - enemigos detectados: " + hits.Length);

        foreach (Collider2D hit in hits)
        {
            Debug.Log("Golpeando: " + hit.name);

            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                // Un golpe de ataque resta 1 de vida al enemigo
                enemy.TakeHit(1);
            }
            else if (hit.CompareTag("Enemy"))
            {
                // Por si acaso, si no tiene componente Enemy pero sí tag
                Destroy(hit.gameObject);
            }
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
}
