using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class GameManager : MonoBehaviour
{
    [Header("Player")]
    public Player player;

    [Header("Coins")]
    public int coinCount = 0;
    public TMP_Text coinText;

    [Header("Health")]
    public int maxHearts = 3;
    public int currentHearts;
    public Image[] heartImages;       // Asigna aquí las imágenes de los corazones en el Canvas
    public Sprite fullHeartSprite;    // Sprite de corazón lleno
    public Sprite emptyHeartSprite;   // Sprite de corazón vacío

    [Header("Keys")]
    public int keyCount = 0;
    public TMP_Text keyText;          // Texto en UI para mostrar cuántas llaves tienes
    public int keysToFinish = 0;      // Cuántas llaves hay que recoger para pasar de nivel
    public string nextSceneName;      // Escena a cargar cuando se recojan todas las llaves

    [Header("Scenes")]
    public string gameOverSceneName = "GameOver"; // Escena que se carga cuando el jugador muere

    private void Start()
    {
        currentHearts = maxHearts;
        UpdateCoinUI();
        UpdateHeartsUI();
        UpdateKeyUI();
    }

    // ----------------- COINS -----------------
    public void AddCoin(int amount)
    {
        coinCount += amount;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + coinCount;
        }
    }

    // ----------------- KEYS -----------------
    public void AddKey(int amount)
    {
        keyCount += amount;
        UpdateKeyUI();
        CheckKeysForLevelComplete();
    }

    public void UseKey(int amount)
    {
        keyCount -= amount;
        if (keyCount < 0) keyCount = 0;
        UpdateKeyUI();
    }

    private void UpdateKeyUI()
    {
        if (keyText != null)
        {
            keyText.text = "Keys: " + keyCount;
        }
    }

    private void CheckKeysForLevelComplete()
    {
        if (keysToFinish <= 0) return;

        if (keyCount >= keysToFinish)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                // Si no se ha puesto una escena, recargamos la actual
                Scene current = SceneManager.GetActiveScene();
                SceneManager.LoadScene(current.buildIndex);
            }
        }
    }

    // ----------------- HEALTH -----------------
    public void TakeDamage(int amount)
    {
        currentHearts -= amount;
        if (currentHearts < 0) currentHearts = 0;

        UpdateHeartsUI();

        if (currentHearts <= 0)
        {
            // Ir a la escena de Game Over si está configurada
            if (!string.IsNullOrEmpty(gameOverSceneName))
            {
                SceneManager.LoadScene(gameOverSceneName);
            }
            else
            {
                // Fallback: recargar la escena actual
                Scene current = SceneManager.GetActiveScene();
                SceneManager.LoadScene(current.buildIndex);
            }
        }
    }

    public void Heal(int amount)
    {
        currentHearts += amount;
        if (currentHearts > maxHearts) currentHearts = maxHearts;
        UpdateHeartsUI();
    }

    private void UpdateHeartsUI()
    {
        if (heartImages == null || heartImages.Length == 0) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentHearts)
            {
                heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                heartImages[i].sprite = emptyHeartSprite;
            }
        }
    }

    // ----------------- UI BUTTONS -----------------
    public void BotonSaltar()
    {
        if (player != null)
        {
            player.Saltar();
        }
        else
        {
            Debug.LogError("GameManager: Player no asignado");
        }
    }

    public void BotonAtacar()
    {
        if (player != null)
        {
            player.Atacar();
        }
        else
        {
        Debug.LogError("GameManager: Player no asignado");
        }
    }
}
