using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Buscar el GameManager en la escena
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.AddCoin(value);
            }

            // Destruir la moneda recogida
            Destroy(gameObject);
        }
    }
}
