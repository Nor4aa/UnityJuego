using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWinManager : MonoBehaviour
{
    [Header("Configuración de Victoria")]
    public string keyTag = "Key"; // Asegúrate de que tus llaves tengan este Tag
    public string nextSceneName = "MainMenu"; // Nombre de la escena a la que ir al ganar

    private int totalKeys;
    private int keysCollected = 0;

    void Start()
    {
        // Contamos cuántas llaves hay en la escena al empezar
        totalKeys = GameObject.FindGameObjectsWithTag(keyTag).Length;
        Debug.Log("Total de llaves a recoger: " + totalKeys);
        
        if (totalKeys == 0)
        {
            Debug.LogWarning("No se encontraron objetos con el Tag: " + keyTag);
        }
    }

    // Función que llamaremos cada vez que el jugador recoja una llave
    public void RegisterKeyCollected()
    {
        keysCollected++;
        Debug.Log("Llave recogida: " + keysCollected + "/" + totalKeys);

        if (keysCollected >= totalKeys)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        Debug.Log("¡Has conseguido todas las llaves! Volviendo al menú...");
        // Carga la escena de victoria o el menú principal
        SceneManager.LoadScene(nextSceneName);
    }

    public int GetKeysCollected() { return keysCollected; }
}
