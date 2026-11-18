using UnityEngine;
using UnityEngine.EventSystems;

public class MyDragScript : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;

    [SerializeField] private bool isDraggingObject = false;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDraggingObject = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDraggingObject)
        {
            rectTransform.anchoredPosition += eventData.delta;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDraggingObject = false;
    }
}