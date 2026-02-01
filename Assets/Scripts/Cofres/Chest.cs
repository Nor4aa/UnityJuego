using UnityEngine;

public class Chest : MonoBehaviour
{
    public Sprite closedSprite;
    public Sprite openSprite;
    public bool givesInstantHeal = true;   // Si es true, cura directamente al jugador
    public int healAmount = 1;

    public GameObject potionPrefab;        // Opcional: prefab de poción para instanciar
    public Transform spawnPoint;           // Dónde aparecerá la poción

    private bool isOpen = false;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && closedSprite != null)
        {
            sr.sprite = closedSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen) return;

        if (other.CompareTag("Player"))
        {
            OpenChest();
        }
    }

  private void OpenChest()
{
    isOpen = true;

    if (sr != null && openSprite != null)
    {
        sr.sprite = openSprite;
    }

    if (givesInstantHeal)
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.Heal(healAmount);
        }
    }
    else if (potionPrefab != null)
    {
        Transform spawn = spawnPoint != null ? spawnPoint : transform;
        Instantiate(potionPrefab, spawn.position, Quaternion.identity);
    }

    // Después de abrirse y dar la recompensa, el cofre desaparece
    Destroy(gameObject);
}
}
