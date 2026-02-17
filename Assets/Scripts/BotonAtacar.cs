using UnityEngine;
using UnityEngine.EventSystems;

public class BotonAtacar : MonoBehaviour, IPointerDownHandler
{
    private Player player;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();

        if (player == null)
        {
            Debug.LogError("BotonAtacar: No se encontró el Player");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player != null)
        {
            player.AttackButton();
        }
    }
}
