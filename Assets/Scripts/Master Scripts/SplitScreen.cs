using UnityEngine;
using UnityEngine.EventSystems;

public class SplitScreen : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private int gridCount = 10;

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Item selected.");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Item being dragged.");
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("Item dropped.");
        transform.position = new Vector2(Mathf.Round(transform.position.x / gridCount) * gridCount, Mathf.Round(transform.position.y / gridCount) * gridCount);
    }
}