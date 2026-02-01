using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.Heal(healAmount);
            }

            Destroy(gameObject);
        }
    }
}
