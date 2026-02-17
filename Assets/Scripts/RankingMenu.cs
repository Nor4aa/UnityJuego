using UnityEngine;
using TMPro;

public class RankingMenu : MonoBehaviour
{
    public GameObject panelRanking; // Tu panel de UI (el que tiene el fondo)
    public TextMeshProUGUI textoRanking; // El texto donde escribiremos los tiempos

    // Esta función la llamas desde el botón de "Ranking"
    public void MostrarRanking()
    {
        panelRanking.SetActive(true);
        
        // Aquí pones los nombres EXACTOS de tus escenas de niveles
        float recordNivel1 = GameData.GetBestTime("Level1");
        float recordNivel2 = GameData.GetBestTime("Level2");

        textoRanking.text = "RANKING DE TIEMPOS\n\n" +
                            "Nivel 1: " + GameData.GetFormattedTime(recordNivel1) + "\n" +
                            "Nivel 2: " + GameData.GetFormattedTime(recordNivel2);
    }

    public void CerrarRanking()
    {
        panelRanking.SetActive(false);
    }
}