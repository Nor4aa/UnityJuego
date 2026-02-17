using UnityEngine;

public static class GameData
{
    // Variables temporales del nivel actual
    public static int CoinsCollected = 0;
    public static int KeysCollected = 0;
    public static float LevelTime = 0f;
    
    // Tiempos específicos por nivel (Opcional, pero útil para acceso rápido)
    public static float level1Time;
    public static float level2Time;
    public static float level3Time; 
    public static float level4Time;
    
    public static string CurrentLevelName = "";
    public static string NextLevelName = "";
    
    // Método para guardar (usado por el GameManager al ganar)
    public static void SaveLevelData(int coins, int keys, float time, string currentLevel, string nextLevel)
    {
        CoinsCollected = coins;
        KeysCollected = keys;
        LevelTime = time;
        CurrentLevelName = currentLevel;
        NextLevelName = nextLevel;

        // Asignar a la variable estática según el nivel
        if (currentLevel == "Level1") level1Time = time;
        else if (currentLevel == "Level2") level2Time = time;
        else if (currentLevel == "Level3") level3Time = time;
        else if (currentLevel == "Level4") level4Time = time;

        // Guardar récord permanente para el Ranking
        float bestTime = PlayerPrefs.GetFloat("BestTime_" + currentLevel, 999999f);
        if (time < bestTime)
        {
            PlayerPrefs.SetFloat("BestTime_" + currentLevel, time);
            PlayerPrefs.Save();
        }
    }
    
    // Limpia los datos para empezar de nuevo
    public static void ResetData()
    {
        CoinsCollected = 0;
        KeysCollected = 0;
        LevelTime = 0f;
        CurrentLevelName = "";
        NextLevelName = "";
    }

    // Recupera el mejor tiempo guardado de cualquier nivel
    public static float GetBestTime(string levelName)
    {
        // Si no hay tiempo guardado, devuelve 999999 para que el formato sea "--:--"
        return PlayerPrefs.GetFloat("BestTime_" + levelName, 999999f);
    }
    
    // Formatea el tiempo actual del nivel
    public static string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(LevelTime / 60f);
        int seconds = Mathf.FloorToInt(LevelTime % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Formatea cualquier valor de tiempo (usado en el Ranking)
    public static string GetFormattedTime(float timeValue)
    {
        if (timeValue <= 0 || timeValue >= 999998f) return "--:--";
        int minutes = Mathf.FloorToInt(timeValue / 60f);
        int seconds = Mathf.FloorToInt(timeValue % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}