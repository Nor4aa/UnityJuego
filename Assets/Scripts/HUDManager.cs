using UnityEngine;
using TMPro; // Usamos TextMeshPro para mejor calidad visual

public class HUDManager : MonoBehaviour
{
    [Header("Referencias de Texto")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI keyText;
    public TextMeshProUGUI timeText;

    private float elapsedTime = 0f;
    private int coins = 0;
    private int keys = 0;

    void Start()
    {
        // Inicializamos todo en 0 al empezar
        UpdateCoinUI(0);
        UpdateKeyUI(0);
    }

    void Update()
    {
        // El tiempo empieza en 0 y cuenta hacia adelante
        elapsedTime += Time.deltaTime;
        DisplayTime(elapsedTime);
    }

    // Actualiza el texto de las monedas
    public void UpdateCoinUI(int currentCoins)
    {
        coins = currentCoins;
        coinText.text = coins.ToString();
    }

    // Actualiza el texto de las llaves
    public void UpdateKeyUI(int currentKeys)
    {
        keys = currentKeys;
        keyText.text = keys.ToString();
    }

    // Formatea el tiempo para que se vea como 00:00
    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60); 
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}