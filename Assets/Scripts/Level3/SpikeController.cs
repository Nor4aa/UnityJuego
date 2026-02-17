using UnityEngine;
using System.Collections;

/// <summary>
/// Controlador de pinchos/trampas para Level3
/// Adaptado para GameManager
/// </summary>
public class SpikeController : MonoBehaviour
{
    [Header("Configuración")]
    public int damage = 1;
    public bool isDeadly = true;  // Si mata instantáneamente
    public Transform respawnPoint;  // Punto donde reaparece el player
    
    [Header("Invulnerabilidad")]
    public float invulnerabilityTime = 2f;
    private bool canDamage = true;
    
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canDamage)
        {
            if (gameManager != null)
            {
                if (isDeadly)
                {
                    // Matar al jugador (quitar toda la vida)
                    gameManager.TakeDamage(gameManager.currentHearts);
                }
                else
                {
                    // Solo quitar una vida
                    gameManager.TakeDamage(damage);
                    StartCoroutine(DamageEffect(collision.gameObject));
                }
            }
            
            // Teletransportar al punto de respawn si existe
            if (respawnPoint != null && !isDeadly)
            {
                collision.transform.position = respawnPoint.position;
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canDamage)
        {
            if (gameManager != null)
            {
                if (isDeadly)
                {
                    gameManager.TakeDamage(gameManager.currentHearts);
                }
                else
                {
                    gameManager.TakeDamage(damage);
                    StartCoroutine(DamageEffect(collision.gameObject));
                }
            }
            
            if (respawnPoint != null && !isDeadly)
            {
                collision.transform.position = respawnPoint.position;
            }
        }
    }

    private IEnumerator DamageEffect(GameObject player)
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
        
        // Llamar animación de daño
        Player playerScript = player.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.Hurt();
        }
        
        yield return new WaitForSeconds(invulnerabilityTime);
        canDamage = true;
    }
}
