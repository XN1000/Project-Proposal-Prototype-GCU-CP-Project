using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class TestBehaviour : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;

    private List<TestBehaviour> items;

    public void OnBeginDrag(PointerEventData eventData)
    {
        rectTransform = GetComponent<RectTransform>();  // Recognises the RectTransform component that the object this script is attached to will have.
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;  // Moves the object position by the mouse cursor position when dragged, abiding by delta time.

        foreach (var item in items)
        {
            
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {

    }
}