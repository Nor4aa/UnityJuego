using UnityEngine;
using TMPro;

public class MenuRankingManager : MonoBehaviour
{
    [Header("UI Texts")]
    public TMP_Text textLvl1;
    public TMP_Text textLvl2;
    public TMP_Text textLvl3; 
    public TMP_Text textLvl4;

    void Start()
    {
        // Actualizamos los textos usando las funciones de GameData
        UpdateRankingUI();
    }

    public void UpdateRankingUI()
    {
        // Mostramos los mejores tiempos guardados. Si no hay tiempo, GameData devolverá "--:--"
        if(textLvl1 != null) textLvl1.text = "Nivel 1: " + GameData.GetFormattedTime(GameData.GetBestTime("Level1"));
        if(textLvl2 != null) textLvl2.text = "Nivel 2: " + GameData.GetFormattedTime(GameData.GetBestTime("Level2"));
        if(textLvl3 != null) textLvl3.text = "Nivel 3: " + GameData.GetFormattedTime(GameData.GetBestTime("Level3"));
        if(textLvl4 != null) textLvl4.text = "Nivel 4: " + GameData.GetFormattedTime(GameData.GetBestTime("Level4"));
    }
}