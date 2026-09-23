using UnityEngine;
using UnityEngine.EventSystems;

public class HoldMoveButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [SerializeField] private PlayerController player;
    [SerializeField] private float direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (direction < 0)
        {
            player.MoveLeft();
        }
        else if (direction > 0)
        {
            player.MoveRight();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        player.StopMove();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        player.StopMove();
    }
}