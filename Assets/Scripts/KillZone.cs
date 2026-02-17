using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    [Header("Opciones")]
    public bool useGameOver = true;  // Si usar GameOver o reiniciar directamente
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player cayó en la KillZone");
            
            if (useGameOver)
            {
                // Usar el sistema de GameManager (quita vida o GameOver)
                GameManager gm = FindFirstObjectByType<GameManager>();
                if (gm != null)
                {
                    // Matar al jugador (quitar toda la vida)
                    gm.TakeDamage(gm.currentHearts);
                }
                else
                {
                    // Si no hay GameManager, reiniciar escena
                    ReloadScene();
                }
            }
            else
            {
                // Reiniciar directamente
                ReloadScene();
            }
        }
    }
    
    private void ReloadScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
