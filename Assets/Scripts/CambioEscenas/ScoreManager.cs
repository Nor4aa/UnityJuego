using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Sistema de puntuaciones con ranking Top 5
/// Guarda y carga puntuaciones usando PlayerPrefs
/// </summary>
public static class ScoreManager
{
    private const string SCORE_KEY = "HighScore_";
    private const int MAX_SCORES = 5;

    /// <summary>
    /// Calcula la puntuación total basada en monedas, llaves y tiempo
    /// </summary>
    public static int CalculateScore(int coins, int keys, float time)
    {
        int score = 0;
        
        // Puntos por monedas (100 puntos cada una)
        score += coins * 100;
        
        // Puntos por llaves (500 puntos cada una)
        score += keys * 500;
        
        // Bonus por tiempo (máximo 3000 puntos si completas en menos de 30 segundos)
        // El bonus disminuye gradualmente hasta 0 puntos si tardas más de 5 minutos
        float timeBonus = Mathf.Max(0, 3000 - (time * 10));
        score += Mathf.RoundToInt(timeBonus);
        
        return score;
    }

    /// <summary>
    /// Guarda una puntuación si está en el Top 5
    /// </summary>
    public static bool SaveScore(int newScore)
    {
        List<int> scores = GetAllScores();
        
        // Añadir nueva puntuación
        scores.Add(newScore);
        
        // Ordenar de mayor a menor
        scores.Sort((a, b) => b.CompareTo(a));
        
        // Mantener solo las mejores 5
        if (scores.Count > MAX_SCORES)
        {
            scores.RemoveRange(MAX_SCORES, scores.Count - MAX_SCORES);
        }
        
        // Guardar en PlayerPrefs
        for (int i = 0; i < scores.Count; i++)
        {
            PlayerPrefs.SetInt(SCORE_KEY + i, scores[i]);
        }
        PlayerPrefs.Save();
        
        // Retornar si la puntuación entró en el ranking
        return scores.Contains(newScore) && scores.IndexOf(newScore) < MAX_SCORES;
    }

    /// <summary>
    /// Obtiene todas las puntuaciones guardadas
    /// </summary>
    public static List<int> GetAllScores()
    {
        List<int> scores = new List<int>();
        
        for (int i = 0; i < MAX_SCORES; i++)
        {
            if (PlayerPrefs.HasKey(SCORE_KEY + i))
            {
                scores.Add(PlayerPrefs.GetInt(SCORE_KEY + i));
            }
        }
        
        return scores;
    }

    /// <summary>
    /// Obtiene la mejor puntuación
    /// </summary>
    public static int GetHighScore()
    {
        if (PlayerPrefs.HasKey(SCORE_KEY + "0"))
        {
            return PlayerPrefs.GetInt(SCORE_KEY + "0");
        }
        return 0;
    }

    /// <summary>
    /// Borra todas las puntuaciones (para testing)
    /// </summary>
    public static void ClearAllScores()
    {
        for (int i = 0; i < MAX_SCORES; i++)
        {
            PlayerPrefs.DeleteKey(SCORE_KEY + i);
        }
        PlayerPrefs.Save();
    }
}
