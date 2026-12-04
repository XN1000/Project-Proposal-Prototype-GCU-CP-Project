using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class TestDragging : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IDragHandler
{
    private RectTransform rectTransform;

    public TestSwapping swapItem;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        swapItem = GetComponentInParent<TestSwapping>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        swapItem.SetDraggedItem(rectTransform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        swapItem.NullifyDraggedItem();
    }
}