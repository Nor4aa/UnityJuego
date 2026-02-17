using UnityEngine;
using TMPro;   // Necesario para TextMeshPro

public class PlayerSelectMenu : MonoBehaviour
{
    [Header("Panel")]
    public GameObject playersPanel;    // El panel que se abre/cierra
    public GameObject mainPanel;      // Botón para abrir el panel (opcional)
    [Header("UI opcional")]
    public TMP_Text playerNameText;    // Texto con el nombre del jugador (opcional)

    [Header("Config")]
    public string[] playerNames;       // Nombres visibles: "Player 1", "Player 2", ...
    public int maxPlayers = 2;         // Cuántos personajes tienes

    private int currentIndex = 0;
    private const string PrefKey = "PlayerSkinIndex";

    private void Start()
    {
        // Leer el personaje guardado (por defecto 0)
        currentIndex = PlayerPrefs.GetInt(PrefKey, 0);
        UpdateUI();

        // Asegurar que el panel está oculto al inicio
        if (playersPanel != null)
            playersPanel.SetActive(false);
    }

    // ----- Abrir / cerrar panel -----
    public void OpenPanel()
    {
        if (playersPanel != null)
            playersPanel.SetActive(false);

        if (playersPanel != null)
            playersPanel.SetActive(true);

     Debug.Log($"OpenPanel called. mainPanel={mainPanel?.name} active={mainPanel?.activeSelf}");
    if (mainPanel != null) mainPanel.SetActive(false);
    if (playersPanel != null) playersPanel.SetActive(true);
    Debug.Log($"After Open: main={mainPanel?.activeSelf} players={playersPanel?.activeSelf}");
    }

    public void ClosePanel()
    {
        if (playersPanel != null)
            playersPanel.SetActive(false);
        if (mainPanel != null)
            mainPanel.SetActive(true);
            Debug.Log("ClosePanel called");
    if (playersPanel != null) playersPanel.SetActive(false);
    if (mainPanel != null) mainPanel.SetActive(true);

    }

    // ----- Cambiar jugador -----
    public void NextPlayer()
    {
        currentIndex++;
        if (currentIndex >= maxPlayers) currentIndex = 0;
        SaveAndUpdate();
    }

    public void PreviousPlayer()
    {
        currentIndex--;
        if (currentIndex < 0) currentIndex = maxPlayers - 1;
        SaveAndUpdate();
    }

    // Confirmar (puedes llamar esto desde el botón Confirmar)
    public void ConfirmSelection()
    {
        SaveAndUpdate();
        ClosePanel();
    }

    private void SaveAndUpdate()
    {
        PlayerPrefs.SetInt(PrefKey, currentIndex);
        PlayerPrefs.Save();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (playerNameText != null && playerNames != null && playerNames.Length > 0)
        {
            int safeIndex = Mathf.Clamp(currentIndex, 0, playerNames.Length - 1);
            playerNameText.text = playerNames[safeIndex];
        }
    }
}