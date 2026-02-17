using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Joystick Components")]
    public RectTransform joystickBackground;  // El fondo del joystick (círculo grande)
    public RectTransform joystickHandle;      // La palanca (círculo pequeño)
    
    [Header("Settings")]
    public float handleRange = 50f;  // Qué tan lejos puede moverse la palanca
    public float deadZone = 0.1f;    // Zona muerta del joystick
    
    private Vector2 inputDirection;
    private Player player;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
        
        if (player == null)
        {
            Debug.LogError("VirtualJoystick: No se encontró el Player");
        }
        else
        {
            Debug.Log("VirtualJoystick: Player encontrado correctamente");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickBackground == null) return;
        
        Vector2 position;
        
        // Convertir posición del mouse/touch a posición local del joystick
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        // Normalizar la posición (-1 a 1)
        float backgroundRadius = joystickBackground.sizeDelta.x / 2f;
        position = position / backgroundRadius;
        
        // Limitar a un círculo
        inputDirection = Vector2.ClampMagnitude(position, 1f);
        
        // Mover la palanca visualmente
        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = inputDirection * handleRange;
        }
        
        // Aplicar movimiento al player
        ApplyMovement();
    }
    
    private void ApplyMovement()
    {
        if (player == null) return;
        
        float horizontal = inputDirection.x;
        
        // Aplicar zona muerta
        if (Mathf.Abs(horizontal) < deadZone)
        {
            horizontal = 0f;
        }
        
        // Usar SetMovement para valor gradual
        player.SetMovement(horizontal);
        
        Debug.Log("Joystick - inputDirection.x: " + inputDirection.x + ", horizontal: " + horizontal);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Resetear joystick al centro
        inputDirection = Vector2.zero;
        
        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = Vector2.zero;
        }
        
        // Detener movimiento
        if (player != null)
        {
            player.SetMovement(0f);
        }
        
        Debug.Log("Joystick soltado");
    }
    
    // Obtener el valor del input (-1 a 1)
    public float GetHorizontalInput()
    {
        return inputDirection.x;
    }
}
