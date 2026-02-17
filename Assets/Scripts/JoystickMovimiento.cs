using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickMovimiento : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform baseJoystick;
    public RectTransform palancaJoystick;
    public float radioMaximo = 60f;

    // NUEVO: Referencia al script del jugador
    public Player playerScript; 

    private Vector2 direccion;
    public Vector2 Direccion => direccion;

    public void OnPointerDown(PointerEventData eventData)
    {
        MoverPalanca(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        MoverPalanca(eventData);
    }

    void MoverPalanca(PointerEventData eventData)
    {
        Vector2 posicionLocal;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            baseJoystick,
            eventData.position,
            eventData.pressEventCamera,
            out posicionLocal
        );

        posicionLocal = Vector2.ClampMagnitude(posicionLocal, radioMaximo);

        palancaJoystick.anchoredPosition = posicionLocal;
        direccion = posicionLocal / radioMaximo;

        // NUEVO: Avisar al personaje que se mueva
        if (playerScript != null)
        {
            playerScript.SetMovement(direccion.x);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        palancaJoystick.anchoredPosition = Vector2.zero;
        direccion = Vector2.zero;

        // NUEVO: Avisar al personaje que se detenga
        if (playerScript != null)
        {
            playerScript.SetMovement(0f);
        }
    }
}