using UnityEngine;

public class Draggables : MonoBehaviour
{
    private bool isBeingDragged = false;
    private Vector3 mouseDragStartPos;
    private Vector3 spriteDragStartPos;

    public delegate void DragEndDelegate(Draggables draggableObject);
    public DragEndDelegate dragEndCallback;

    private void OnMouseDown()
    {
        isBeingDragged = true;
        mouseDragStartPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        spriteDragStartPos = transform.localPosition;
    }

    private void OnMouseDrag()
    {
        if (isBeingDragged)
        {
            transform.localPosition = spriteDragStartPos + (Camera.main.ScreenToWorldPoint(Input.mousePosition) - mouseDragStartPos);
        }
    }

    private void OnMouseUp()
    {
        isBeingDragged = false;
        dragEndCallback(this);
    }
}