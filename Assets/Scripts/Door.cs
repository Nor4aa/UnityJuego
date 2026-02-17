using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string sceneToLoad;   // Nombre de la escena siguiente (después del WinScreen)
    public bool showWinScreen = true; // Si mostrar WinScreen o ir directamente al siguiente nivel

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm == null) return;

            if (gm.keyCount > 0)
            {
                if (showWinScreen)
                {
                    // Mostrar pantalla de victoria con estadísticas
                    gm.CompleteLevelWithWinScreen(sceneToLoad);
                }
                else
                {
                    // Usar llave e ir directamente al siguiente nivel
                    gm.UseKey(1);
                    if (!string.IsNullOrEmpty(sceneToLoad))
                    {
                        SceneManager.LoadScene(sceneToLoad);
                    }
                    else
                    {
                        Scene current = SceneManager.GetActiveScene();
                        SceneManager.LoadScene(current.buildIndex);
                    }
                }
            }
            else
            {
                Debug.Log("La puerta está cerrada: necesitas una llave.");
            }
        }
    }
}
