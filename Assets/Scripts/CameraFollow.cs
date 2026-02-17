using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;  // El player a seguir
    
    [Header("Settings")]
    public float smoothSpeed = 5f;  // Qué tan suave sigue la cámara
    public Vector3 offset = new Vector3(0f, 2f, -10f);  // Distancia de la cámara al player
    
    [Header("Limits (opcional)")]
    public bool useLimits = false;
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    private void Start()
    {
        // Si no se asignó target, buscar el Player
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("CameraFollow: Player encontrado automáticamente");
            }
            else
            {
                Debug.LogError("CameraFollow: No se encontró el Player. Asigna el target manualmente.");
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Calcular posición deseada
        Vector3 desiredPosition = target.position + offset;
        
        // Aplicar límites si están activados
        if (useLimits)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        // Movimiento suave
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // Aplicar posición
        transform.position = smoothedPosition;
    }
}
