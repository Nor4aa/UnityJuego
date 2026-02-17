using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Configuracion")]
    public int value = 1;
    public bool isKey = false; // Marcar esto en el Inspector si es una llave

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Solo el jugador puede recoger objetos
        if (other.CompareTag("Player"))
        {
            // Buscamos el GameManager de forma segura
            GameManager gm = Object.FindFirstObjectByType<GameManager>();

            if (gm != null)
            {
                if (isKey)
                {
                    Debug.Log("Llave recogida!");
                    gm.AddKey(1); // Suma la llave y activa UpdateKeyUI()
                }
                else
                {
                    Debug.Log("Moneda recogida! Valor: " + value);
                    gm.AddCoin(value); // Suma la moneda y activa UpdateCoinUI()
                }
            }
            else
            {
                Debug.LogError("¡ERROR! No se encuentra el script GameManager en la escena.");
            }

            // Destruimos el objeto recogido
            Destroy(gameObject);
        }
    }
}