using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType
    {
        MoveLeft,
        MoveRight,
        Jump,
        Attack
    }

    public ButtonType buttonType;
    private Player player;

    private void Start()
    {
        // Buscar el Player en la escena
        player = FindFirstObjectByType<Player>();
        
        if (player == null)
        {
            Debug.LogError("MobileButton: No se encontró el Player en la escena");
        }
    }

    // Cuando se PRESIONA el botón
    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) return;

        switch (buttonType)
        {
            case ButtonType.MoveLeft:
                player.MoveLeft();
                break;
            case ButtonType.MoveRight:
                player.MoveRight();
                break;
            case ButtonType.Jump:
                player.JumpButton();
                break;
            case ButtonType.Attack:
                player.AttackButton();
                break;
        }
    }

    // Cuando se SUELTA el botón
    public void OnPointerUp(PointerEventData eventData)
    {
        if (player == null) return;

        // Solo detener movimiento si es botón de dirección
        if (buttonType == ButtonType.MoveLeft || buttonType == ButtonType.MoveRight)
        {
            player.StopMoving();
        }
    }
}
