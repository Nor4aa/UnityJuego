using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string sceneToLoad;   // Nombre de la escena a cargar cuando tengas llave

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm == null) return;

            if (gm.keyCount > 0)
            {
                gm.UseKey(1);

                if (!string.IsNullOrEmpty(sceneToLoad))
                {
                    SceneManager.LoadScene(sceneToLoad);
                }
                else
                {
                    // Si no se especifica escena, recargamos la actual como ejemplo
                    Scene current = SceneManager.GetActiveScene();
                    SceneManager.LoadScene(current.buildIndex);
                }
            }
            else
            {
                Debug.Log("La puerta está cerrada: necesitas una llave.");
            }
        }
    }
}
