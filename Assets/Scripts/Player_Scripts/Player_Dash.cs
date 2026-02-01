using UnityEngine;
using System.Collections;

public class Player_Dash : MonoBehaviour
{
    public float dash_Force = 10f;
    public float dash_Duracion = 0.35f;
    private bool facingRight;
    public Rigidbody2D rb;
    private Animator anim;
    private bool isDashing;
    private float direction;
    private Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isDashing = false;
        facingRight = true;
        player = GetComponent<Player>();
        anim = GetComponent<Animator>();

        // Si el Rigidbody2D no se ha asignado desde el inspector, lo cogemos del propio objeto
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        if (move > 0f)
        {
            facingRight = true;
        }
        else if (move < 0f)
        {
            facingRight = false;
        }

        // Iniciamos el dash solo en el aire para no interferir con el movimiento normal
        if (Input.GetMouseButtonDown(1) && !isDashing && player != null && player.isGround == false)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;

        if (facingRight)
        {
            direction = 1f;
        }
        else
        {
            direction = -1f;
        }

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(dash_Force * direction, 0f);
        }

        yield return new WaitForSeconds(dash_Duracion);

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 3f;
        }

        isDashing = false;
    }
}
