using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ObjectDragging : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public Transform returnPoint = null;

    public Transform placeholderPoint = null;

    GameObject placeholderObj = null;


    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging Start.");

        placeholderObj = new GameObject();
        placeholderObj.transform.SetParent(this.transform.parent);

        LayoutElement layoutElement = placeholderObj.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = this.GetComponent<LayoutElement>().preferredWidth;
        layoutElement.preferredHeight = this.GetComponent<LayoutElement>().preferredHeight;

        layoutElement.flexibleWidth = 0;
        layoutElement.flexibleHeight = 0;

        placeholderObj.transform.SetSiblingIndex(this.transform.GetSiblingIndex());

        returnPoint = this.transform.parent;
        placeholderPoint = returnPoint;
        this.transform.SetParent(this.transform.parent.parent);
        //this.transform.SetParent(this.transform.root);

        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging...");

        this.transform.position = eventData.position;

        if (placeholderObj.transform.parent != placeholderPoint)
        {
            placeholderObj.transform.SetParent(placeholderPoint);
        }

        int newSiblingIndex = placeholderPoint.childCount;

        for (int i = 0; i < placeholderPoint.childCount; i++)
        {
            if (this.transform.position.x < placeholderPoint.GetChild(i).position.x)
            {
                newSiblingIndex = i;

                if (placeholderObj.transform.GetSiblingIndex() < newSiblingIndex)
                {
                    newSiblingIndex --;
                }
                break;
            }
        }
        placeholderObj.transform.SetSiblingIndex(newSiblingIndex);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging Stopped.");

        this.transform.SetParent(returnPoint);
        this.transform.SetSiblingIndex(placeholderObj.transform.GetSiblingIndex());

        Destroy(placeholderObj);

        GetComponent<CanvasGroup>().blocksRaycasts = true;
    }
}