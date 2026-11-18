using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectSwapping : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag = null)
        {
            return;
        }

        ObjectDragging draggedObject = eventData.pointerDrag.GetComponent<ObjectDragging>();
        if (draggedObject != null)
        {
            draggedObject.placeholderPoint = this.transform;
        }
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerDrag = null)
        {
            return;
        }

        ObjectDragging draggedObject = eventData.pointerDrag.GetComponent<ObjectDragging>();
        if (draggedObject != null && draggedObject.placeholderPoint == this.transform)
        {
            draggedObject.placeholderPoint = draggedObject.returnPoint;
        }
    }

    void IDropHandler.OnDrop(PointerEventData eventData)
    {
        Debug.Log(eventData.pointerDrag.name + " was dropped on " + gameObject.name);

        ObjectDragging draggedObject = eventData.pointerDrag.GetComponent<ObjectDragging>();
        if (draggedObject != null)
        {
            draggedObject.returnPoint = this.transform;
        }
    }
}