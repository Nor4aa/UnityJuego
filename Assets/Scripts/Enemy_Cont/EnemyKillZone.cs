using UnityEngine;

public class EnemyKillZone : MonoBehaviour
{
    private Enemy parentEnemy;

    private void Awake()
    {
        parentEnemy = GetComponentInParent<Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // KillZone desactivada: solo log para depurar
        Debug.Log("EnemyKillZone Trigger con Player (no destruye enemigo)");

        // Opcional: pequeño impulso hacia arriba al jugador, sin matar enemigo
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8f);
        }
    }
}