using UnityEngine;

/// <summary>
/// Detecta cuando el player mata a un enemigo (saltando encima)
/// Adaptado para el sistema de GameAventure
/// </summary>
public class ColliderDeath : MonoBehaviour
{
    [Header("Audio (opcional)")]
    public AudioSource deathSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Reproducir sonido si existe
            if (deathSound != null)
            {
                deathSound.Play();
            }

            // Destruir el enemigo padre
            EnemigoController enemigo = GetComponentInParent<EnemigoController>();
            if (enemigo != null)
            {
                enemigo.DestroyEnemy();
            }
            else
            {
                // Si no tiene EnemigoController, destruir el objeto padre
                if (transform.parent != null)
                {
                    Destroy(transform.parent.gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
