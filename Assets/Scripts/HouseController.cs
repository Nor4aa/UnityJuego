using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HouseController : MonoBehaviour
{
    [Header("Interacción")]
    [SerializeField] private bool triggerActive = false;
    public Image textoInteraccion;  // Imagen/texto que dice "Presiona E"
    public int llavesRequeridas = 1; // Cuántas llaves necesita el jugador
    public bool pasarAutomatico = true; // Si pasa automáticamente al tocar o requiere E

    [Header("Audio")]
    public AudioSource sonidoVictoria;

    [Header("Siguiente Nivel")]
    public string siguienteNivel = "Level2"; // Nombre del siguiente nivel
    public bool mostrarWinScreen = true;     // Si mostrar WinScreen o ir directo

    private GameManager gameManager;

    private void Start()
    {
        // Ocultar texto de interacción al inicio
        if (textoInteraccion != null)
        {
            textoInteraccion.gameObject.SetActive(false);
        }

        // Buscar el GameManager
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (triggerActive && Input.GetKeyDown(KeyCode.E))
        {
            IntentarPasarNivel();
        }
    }

    private void IntentarPasarNivel()
    {
        if (gameManager == null)
        {
            Debug.LogError("No se encontró GameManager en la escena");
            return;
        }

        // Verificar si tiene suficientes llaves
        if (gameManager.keyCount >= llavesRequeridas)
        {
            // Usar las llaves
            gameManager.UseKey(llavesRequeridas);
            
            // Pasar nivel con o sin sonido
            if (sonidoVictoria != null)
            {
                StartCoroutine(PasarNivelConSonido());
            }
            else
            {
                PasarNivel();
            }
        }
        else
        {
            Debug.Log("Necesitas " + llavesRequeridas + " llave(s) para entrar. Tienes: " + gameManager.keyCount);
        }
    }

    IEnumerator PasarNivelConSonido()
    {
        // Reproducir sonido de victoria
        sonidoVictoria.Play();

        // Esperar a que termine el sonido
        yield return new WaitForSeconds(sonidoVictoria.clip.length);

        PasarNivel();
    }

    private void PasarNivel()
    {
        if (mostrarWinScreen)
        {
            // Mostrar WinScreen con estadísticas
            gameManager.CompleteLevelWithWinScreen(siguienteNivel);
        }
        else
        {
            // Ir directamente al siguiente nivel
            if (!string.IsNullOrEmpty(siguienteNivel))
            {
                SceneManager.LoadScene(siguienteNivel);
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player tocó la casa. Llaves: " + (gameManager != null ? gameManager.keyCount : 0));
            
            // Verificar si tiene llaves suficientes
            if (gameManager != null && gameManager.keyCount >= llavesRequeridas)
            {
                if (pasarAutomatico)
                {
                    // Pasar automáticamente
                    Debug.Log("Pasando nivel automáticamente...");
                    IntentarPasarNivel();
                }
                else
                {
                    // Requiere presionar E
                    if (textoInteraccion != null)
                    {
                        textoInteraccion.gameObject.SetActive(true);
                    }
                    triggerActive = true;
                }
            }
            else
            {
                Debug.Log("Necesitas " + llavesRequeridas + " llave(s) para entrar. Tienes: " + (gameManager != null ? gameManager.keyCount : 0));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (textoInteraccion != null)
            {
                textoInteraccion.gameObject.SetActive(false);
            }
            triggerActive = false;
        }
    }
}
