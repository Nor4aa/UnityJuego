using UnityEngine;

/// <summary>
/// Controlador de coleccionables para Level3
/// Adaptado para GameManager (monedas, llaves, vidas)
/// </summary>
public class PowerUpsController : MonoBehaviour
{
    public enum PowerUpType
    {
        Coin,       // Moneda
        Key,        // Llave
        Health      // Vida/Corazón
    }
    
    [Header("Tipo de coleccionable")]
    public PowerUpType type = PowerUpType.Coin;
    
    [Header("Valor")]
    public int value = 1;
    
    [Header("Audio (opcional)")]
    public AudioSource collectSound;
    
    [Header("Animación (opcional)")]
    private Animator anim;
    private bool collected = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !collected)
        {
            collected = true;
            
            // Animación si existe
            if (anim != null)
            {
                anim.SetBool("tocada", true);
            }
            
            // Sonido si existe
            if (collectSound != null)
            {
                collectSound.Play();
            }
            
            // Buscar GameManager
            GameManager gm = FindFirstObjectByType<GameManager>();
            
            if (gm != null)
            {
                switch (type)
                {
                    case PowerUpType.Coin:
                        gm.AddCoin(value);
                        break;
                    case PowerUpType.Key:
                        gm.AddKey(value);
                        break;
                    case PowerUpType.Health:
                        gm.Heal(value);
                        break;
                }
            }
            
            // Destruir después de un momento (para que se vea la animación)
            Destroy(gameObject, 0.5f);
        }
    }
}
