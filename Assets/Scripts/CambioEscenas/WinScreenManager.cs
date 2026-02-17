using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class WinScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text coinsText;
    public TMP_Text keysText;
    public TMP_Text timeText;
    public TMP_Text levelNameText;
    public TMP_Text scoreText;        // Puntuación total
    public TMP_Text newRecordText;    // Texto "¡Nuevo Récord!" (opcional)
    
    [Header("Stars")]
    public Image star1;  // Primera estrella
    public Image star2;  // Segunda estrella
    public Image star3;  // Tercera estrella
    
    [Header("Star Colors")]
    public Color starActiveColor = Color.white;     // Color cuando está activa (blanco = normal)
    public Color starInactiveColor = Color.gray;   // Color cuando está inactiva (gris)
    
    [Header("Time Thresholds (en segundos)")]
    public float timeFor3Stars = 60f;   // 1 minuto o menos = 3 estrellas
    public float timeFor2Stars = 120f;  // 2 minutos o menos = 2 estrellas
    // Más de 2 minutos = 1 estrella
    
    [Header("Buttons")]
    public Button replayButton;
    public Button nextLevelButton;
    
    // Variables locales para guardar nombres de escena
    private string currentLevelName;
    private string nextLevelName;
    private int finalScore;
    
    private void Start()
    {
        // Guardar nombres de escena localmente
        currentLevelName = GameData.CurrentLevelName;
        nextLevelName = GameData.NextLevelName;
        
        // Calcular y guardar puntuación
        CalculateAndSaveScore();
        
        // Mostrar los datos del nivel completado
        UpdateUI();
        
        // Actualizar estrellas según el tiempo
        UpdateStars();
        
        // Configurar los botones
        if (replayButton != null)
        {
            replayButton.onClick.AddListener(ReplayLevel);
        }
        
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(LoadNextLevel);
            
            // Desactivar el botón si no hay siguiente nivel
            if (string.IsNullOrEmpty(nextLevelName))
            {
                nextLevelButton.interactable = false;
            }
        }
    }
    
    private void UpdateUI()
    {
        if (coinsText != null)
        {
            coinsText.text = GameData.CoinsCollected.ToString();
        }
        
        if (keysText != null)
        {
            keysText.text = GameData.KeysCollected.ToString();
        }
        
        if (timeText != null)
        {
            timeText.text = GameData.GetFormattedTime();
        }
        
        if (levelNameText != null)
        {
            levelNameText.text = "¡" + currentLevelName + " Completado!";
        }
        
        if (scoreText != null)
        {
            scoreText.text = finalScore.ToString();
        }
    }
    
    private void CalculateAndSaveScore()
    {
        // Calcular puntuación
        finalScore = ScoreManager.CalculateScore(
            GameData.CoinsCollected,
            GameData.KeysCollected,
            GameData.LevelTime
        );
        
        // Guardar en el ranking
        bool isNewRecord = ScoreManager.SaveScore(finalScore);
        
        // Mostrar mensaje de nuevo récord si aplica
        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(isNewRecord);
        }
    }
    
    private void UpdateStars()
    {
        int starsEarned = CalculateStars(GameData.LevelTime);
        
        // Actualizar cada estrella cambiando su color
        if (star1 != null)
        {
            star1.color = (starsEarned >= 1) ? starActiveColor : starInactiveColor;
        }
        
        if (star2 != null)
        {
            star2.color = (starsEarned >= 2) ? starActiveColor : starInactiveColor;
        }
        
        if (star3 != null)
        {
            star3.color = (starsEarned >= 3) ? starActiveColor : starInactiveColor;
        }
    }
    
    private int CalculateStars(float time)
    {
        if (time <= timeFor3Stars)
        {
            return 3; // Menos de 1 minuto = 3 estrellas
        }
        else if (time <= timeFor2Stars)
        {
            return 2; // Entre 1 y 2 minutos = 2 estrellas
        }
        else
        {
            return 1; // Más de 2 minutos = 1 estrella
        }
    }
    
    public void ReplayLevel()
    {
        if (!string.IsNullOrEmpty(currentLevelName))
        {
            GameData.ResetData();
            SceneManager.LoadScene(currentLevelName);
        }
    }
    
    public void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelName))
        {
            GameData.ResetData();
            SceneManager.LoadScene(nextLevelName);
        }
    }
    
    public void LoadMainMenu()
    {
        GameData.ResetData();
        SceneManager.LoadScene("MainMenu");
    }
}
