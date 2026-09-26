using UnityEngine;
using UnityEngine.EventSystems;

public class MobileDirectionButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private PlayerMovement player;
    [SerializeField] private Vector2 direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        player.SetMobileDirection(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        player.StopMobileMovement();
    }
}