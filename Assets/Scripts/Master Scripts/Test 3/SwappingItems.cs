using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class SwappingItems : MonoBehaviour
{
    [SerializeField] private List<DraggableItems> items;

    [SerializeField] private RectTransform currentItemDragged;

    [SerializeField] private RectTransform itemToBeSwapped;


    void Start()
    {
        PopulateItems();
    }

    void Update()
    {
        if (currentItemDragged != null)
        {
            SwapDraggedItem();
        }
    }

    private void PopulateItems()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            items.Add(transform.GetChild(i).GetComponent<DraggableItems>());
        }
    }

    public void SetDraggedItem(RectTransform currentItemDragged)
    {
        this.currentItemDragged = currentItemDragged;
    }

    public void NullifyDraggedItem()
    {
        currentItemDragged = null;
    }

    private void SwapDraggedItem()
    {
        foreach (var item in items)
        {
            if (item == currentItemDragged) 
            {
                continue;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(item.GetComponent<RectTransform>(), Input.mousePosition, Camera.main, out Vector2 localPoint);

            if (currentItemDragged.rect.Contains(localPoint))
            {
                itemToBeSwapped = item.GetComponent<RectTransform>();
                currentItemDragged.transform.SetSiblingIndex(item.transform.GetSiblingIndex());
                itemToBeSwapped = null;
                
                if (itemToBeSwapped == null)
                {
                    return;
                }
            }
        }
    }
}