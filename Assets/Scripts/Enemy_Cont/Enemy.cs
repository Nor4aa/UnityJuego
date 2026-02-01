using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Damage to Player")]
    public int damage = 1;

    [Header("Health")]
    public int maxHealth = 3;   // número de golpes que aguanta
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeHit(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy OnCollisionEnter2D con Player");

            // Quitar vida
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                Debug.Log("Enemy llama a TakeDamage(" + damage + ")");
                gm.TakeDamage(damage);
            }
            else
            {
                Debug.LogError("Enemy no encuentra GameManager en la escena");
            }

            // Animación de daño en el jugador
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.Hurt();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy OnTriggerEnter2D con Player");

            // Quitar vida
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                Debug.Log("Enemy (trigger) llama a TakeDamage(" + damage + ")");
                gm.TakeDamage(damage);
            }
            else
            {
                Debug.LogError("Enemy (trigger) no encuentra GameManager en la escena");
            }

            // Animación de daño en el jugador
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                player.Hurt();
            }
        }
    }
}
