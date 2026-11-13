using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DraggableItems : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;

    [SerializeField] private SwappingItems swapItem;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        swapItem = GetComponentInParent<SwappingItems>();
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