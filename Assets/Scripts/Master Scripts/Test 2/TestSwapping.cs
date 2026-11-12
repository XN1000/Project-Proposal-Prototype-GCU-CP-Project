using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class TestSwapping : MonoBehaviour
{
    public List<TestDragging> items;
    public RectTransform currentItemDragged;
    public RectTransform itemToBeSwapped;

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
            items.Add(transform.GetChild(i).GetComponent<TestDragging>());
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