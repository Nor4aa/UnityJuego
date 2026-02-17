using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Controlador de enemigos para Level3 - Adaptado para GameManager
/// </summary>
public class EnemigoController : MonoBehaviour
{
    protected GameObject player;
    protected GameManager gameManager;

    public GameObject enemigo;
    public float velocidad = 2f;
    public Vector3 posicionFin;
    public Vector3 posicionInicial;
    private bool moviendoAFin;

    protected Rigidbody2D rb;
    protected SpriteRenderer sprite;
    public bool flip = true;
    public bool staticFlip = false;

    public int finX, finY;
    
    [Header("Daño")]
    public int damage = 1;
    public float invulnerabilityTime = 2f;
    private bool canDamage = true;

    void Start()
    {
        posicionInicial = transform.position;
        posicionFin = new Vector3(posicionInicial.x + finX, posicionInicial.y + finY, posicionInicial.z);
        moviendoAFin = true;

        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        enemigo = gameObject;
        
        // Buscar GameManager
        gameManager = FindFirstObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        MoverEnemigo();
    }

    protected virtual void MoverEnemigo()
    {
        Vector3 posicionDestino;

        if (moviendoAFin)
        {
            posicionDestino = posicionFin;

            if (!staticFlip)
                sprite.flipX = flip;
        }
        else
        {
            posicionDestino = posicionInicial;

            if (!staticFlip)
                sprite.flipX = !flip;
        }


        transform.position = Vector3.MoveTowards(transform.position, posicionDestino, velocidad * Time.deltaTime);
        //mueve desde la posicion en la que estemos ahota a la posicion que se le indica a esa velocidad

        if (transform.position == posicionFin)
            moviendoAFin = false;
        if (transform.position == posicionInicial)
            moviendoAFin = true;
    }


    public void Flip()
    {
        if (rb.linearVelocity.x > 0f)
        {
            sprite.flipX = false;
        }
        else if (rb.linearVelocity.x < 0f)
        {
            sprite.flipX = true;
        }
    }

    public void DestruyeObjeto()
    {
        Destroy(enemigo);
    }


    public virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canDamage)
        {
            player = collision.gameObject;
            
            // Usar GameManager para quitar vida
            if (gameManager != null)
            {
                gameManager.TakeDamage(damage);
            }
            
            // Efecto visual de daño
            StartCoroutine(DamageEffect(collision));
        }
    }

    protected IEnumerator DamageEffect(Collision2D collision)
    {
        canDamage = false;
        
        // Efecto visual
        SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
        if (playerSprite != null)
        {
            playerSprite.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            playerSprite.color = Color.white;
        }
        
        // Llamar animación de daño si existe
        Player playerScript = player.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.Hurt();
        }
        
        yield return new WaitForSeconds(invulnerabilityTime);
        canDamage = true;
    }

    public void DestroyEnemy()
    {
        Destroy(enemigo);
    }
}
