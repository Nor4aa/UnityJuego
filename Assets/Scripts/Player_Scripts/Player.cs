using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 7f;
    public float jumpHeight = 8f;

    public JoystickMovimiento joystick;

    private float movement;

    private Animator anim;
    private Rigidbody2D rb;
    [HideInInspector] public bool isGround;

    public Transform groundCheckPoint;
    public float groundCheckRadius = 0.2f;
    public LayerMask whatIsGround;

    [Header("Attack")]
    public Transform attackPoint;
    public float attackRadius = 0.5f;
    public LayerMask whatIsEnemy;

    public int jumpCount = 2;
    private int totalJumps;

    private bool facing_right;

    void Start()
    {
        movement = 0f;
        isGround = true;
        facing_right = true;
        totalJumps = jumpCount;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();


        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>(true);
        }

        Debug.Log("Animator final usado: " + anim);


    }

    void Update()
    {
        movement = joystick.Direccion.x;
        // COMPROBAR SUELO
        Collider2D collInfo = Physics2D.OverlapCircle(
            groundCheckPoint.position,
            groundCheckRadius,
            whatIsGround
        );

        if (collInfo != null)
        {
            isGround = true;
            if (anim != null) anim.SetBool("Jump", false);
        }
        else
        {
            isGround = false;
        }

        Flip();

        // ANIMACIÓN DE CORRER
       if (anim != null) anim.SetFloat("Run", 1f);
        if (anim != null) anim.SetFloat("Run", 0f);

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocity.y);
    }

    // ======================
    // FUNCIONES PARA BOTONES
    // ======================

    public void MoverIzquierda()
    {
        movement = -1f;
    }

    public void MoverDerecha()
    {
        movement = 1f;
    }

    public void PararMovimiento()
    {
        movement = 0f;
    }

    public void Saltar()
    {
        Debug.Log("BOTÓN SALTAR PULSADO");

        if (totalJumps > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
            totalJumps--;
            if (anim != null) anim.SetBool("Jump", true);
        }
    }

    public void Atacar()
    {   
        Debug.Log("BOTÓN ATACAR PULSADO");
        PlayAttackAnimation();
    }

    // ======================
    // RESTO DEL CÓDIGO IGUAL
    // ======================

    void Flip()
    {
        if (movement < 0f && facing_right)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facing_right = false;
        }
        else if (movement > 0f && !facing_right)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facing_right = true;
        }
    }

    void PlayAttackAnimation()
    {
        int attack_Index = Random.Range(0, 2);

        if (attack_Index == 0)
            if (anim != null) anim.SetTrigger("Attack");
        else
            if (anim != null) anim.SetTrigger("Attack1");

        PerformAttackHit();
    }

    void PerformAttackHit()
    {
        if (attackPoint == null)
    {
        Debug.LogError("attackPoint NO asignado");
        return;
    }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
        attackPoint.position,
        attackRadius
    );

        Debug.Log("Enemigos detectados: " + hits.Length);

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
                enemy.TakeHit(1);
            else if (hit.CompareTag("Enemy"))
                Destroy(hit.gameObject);
        }
    }

    public void Hurt()
    {
        if (anim != null) anim.SetTrigger("Hurt");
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            totalJumps = jumpCount;
            if (anim != null) anim.SetBool("Jump", false);
        }
    }
}
