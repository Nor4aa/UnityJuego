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
    public string winScreenSceneName = "WinScreen"; // Escena de victoria

    [Header("Time")]
    private float levelTime = 0f;
    public TMP_Text timeText; // Mostrar tiempo en UI

    private void Start()
    {
        currentHearts = maxHearts;
        levelTime = 0f; // El tiempo empieza en 0
        
        // Actualizamos todo al iniciar para que marque 0
        UpdateCoinUI();
        UpdateHeartsUI();
        UpdateKeyUI();
        UpdateTimeUI();
    }

    private void Update()
    {
        levelTime += Time.deltaTime;
        UpdateTimeUI();
    }

    private void UpdateTimeUI()
    {
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(levelTime / 60f);
            int seconds = Mathf.FloorToInt(levelTime % 60f);
            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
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
            coinText.text = coinCount.ToString();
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
            keyText.text = keyCount.ToString();
        }
    }

    private void CheckKeysForLevelComplete()
    {
        if (keysToFinish <= 0) return;

        if (keyCount >= keysToFinish)
        {
            // CAMBIO: Ahora llamamos a la función que guarda los datos antes de cargar la escena
            CompleteLevelWithWinScreen(nextSceneName);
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
            if (!string.IsNullOrEmpty(gameOverSceneName))
            {
                SceneManager.LoadScene(gameOverSceneName);
            }
            else
            {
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
            if (heartImages[i] == null) continue;
            
            if (i < currentHearts)
            {
                if (fullHeartSprite != null)
                    heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                if (emptyHeartSprite != null)
                    heartImages[i].sprite = emptyHeartSprite;
            }
        }
    }

    // ----------------- LEVEL COMPLETE -----------------
    public void CompleteLevelWithWinScreen(string nextLevel)
    {
        string currentLevel = SceneManager.GetActiveScene().name;
        
        // ACTIVADO: Guardamos los datos en GameData para el Ranking y la WinScreen
        GameData.SaveLevelData(coinCount, keyCount, levelTime, currentLevel, nextLevel);
        
        if (!string.IsNullOrEmpty(winScreenSceneName))
        {
            SceneManager.LoadScene(winScreenSceneName);
        }
        else if (!string.IsNullOrEmpty(nextLevel))
        {
            SceneManager.LoadScene(nextLevel);
        }
        else
        {
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }
    }

    // FUNCIONES PARA QUE OTROS SCRIPTS LEAN LOS DATOS
    public int GetTotalCoins() 
    { 
        return coinCount; // Ahora devuelve la variable correcta
    }

    public int GetTotalKeys()
    {
        return keyCount;
    }

    public float GetLevelTime()
    {
        return levelTime;
    }

    // ----------------- UI BUTTONS -----------------
    public void BotonSaltar()
    {
        if (player != null) player.JumpButton();
    }

    public void BotonAtacar()
    {
        if (player != null) player.AttackButton();
    }
}