using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Manager para la escena de Puntuaciones (Top 5)
/// </summary>
public class ScoresScreenManager : MonoBehaviour
{
    [Header("UI - Score Texts")]
    public TMP_Text[] scoreTexts;  // Array de 5 textos para mostrar las puntuaciones
    
    [Header("UI - Alternative Single Text")]
    public TMP_Text allScoresText;  // Alternativa: un solo texto con todas las puntuaciones
    
    [Header("Buttons")]
    public Button backButton;
    
    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu";
    
    private void Start()
    {
        DisplayScores();
        
        if (backButton != null)
        {
            backButton.onClick.AddListener(GoToMainMenu);
        }
    }
    
    private void DisplayScores()
    {
        List<int> scores = ScoreManager.GetAllScores();
        
        // Método 1: Usando array de textos individuales
        if (scoreTexts != null && scoreTexts.Length > 0)
        {
            for (int i = 0; i < scoreTexts.Length; i++)
            {
                if (scoreTexts[i] != null)
                {
                    if (i < scores.Count)
                    {
                        scoreTexts[i].text = (i + 1) + ". " + scores[i].ToString();
                    }
                    else
                    {
                        scoreTexts[i].text = (i + 1) + ". ---";
                    }
                }
            }
        }
        
        // Método 2: Usando un solo texto para todas las puntuaciones
        if (allScoresText != null)
        {
            string scoresDisplay = "";
            for (int i = 0; i < 5; i++)
            {
                if (i < scores.Count)
                {
                    scoresDisplay += (i + 1) + ". " + scores[i].ToString() + "\n";
                }
                else
                {
                    scoresDisplay += (i + 1) + ". ---\n";
                }
            }
            allScoresText.text = scoresDisplay;
        }
    }
    
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
    
    // Método para limpiar puntuaciones (para testing)
    public void ClearScores()
    {
        ScoreManager.ClearAllScores();
        DisplayScores();
    }
}
