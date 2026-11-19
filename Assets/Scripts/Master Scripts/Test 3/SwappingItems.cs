using System.Collections.Generic;
using UnityEngine;

/*
    >>> THIS SCRIPT IS RESPONSIBLE FOR DRAGGABLE OBJECT REPLACEMENT/SWAPPING <<<
    >>> GUIDANCE USED FROM 'Code With K' ON YOUTUBE. <<<
*/

public class SwappingItems : MonoBehaviour
{
    [SerializeField] private List<DraggableItems> items;                        // Defines the amount of draggable objects through a list.

    [SerializeField] private RectTransform currentItemDragged;                  // Defines the RectTransform component as a variable for the current object being dragged.

    [SerializeField] private RectTransform itemToBeSwapped;                     // Defines the RectTransform component as a variable for the current object to be swapped.


    void Start()
    {
        PopulateItems();                                                        // PopulateItems function is called at start.
    }

    void Update()
    {
        if (currentItemDragged != null)
        {
            SwapDraggedItem();                                                  // SwapDraggedItem fucntion is called if there is no object currently being dragged.
        }
    }

    private void PopulateItems()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            items.Add(transform.GetChild(i).GetComponent<DraggableItems>());    // Allows the list of draggable items (objects) to recognise object data (children and components).
        }
    }

    public void SetDraggedItem(RectTransform currentItemDragged)
    {
        this.currentItemDragged = currentItemDragged;                           // Recognises the item to be dragged by mouse as the current item being dragged.
    }

    public void NullifyDraggedItem()
    {
        currentItemDragged = null;                                              // Forgets the item being dragged by mouse, clearing its status to prevent confusion.
    }

    private void SwapDraggedItem()
    {
        foreach (var item in items)                                             // Considers the following code to run for each draggable item:
        {
            if (item == currentItemDragged) 
            {
                continue;                                                       // Checks if an item is currently being dragged then it shouldm't be interrupted.
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(item.GetComponent<RectTransform>(),
            Input.mousePosition, Camera.main, out Vector2 localPoint);          // Actively checks if the object being dragged is meeting another draggable object.

            if (currentItemDragged.rect.Contains(localPoint))
            {
                itemToBeSwapped = item.GetComponent<RectTransform>();           // Recognises the RectTransform component from other draggable objects.

                if (itemToBeSwapped == null)
                {
                    return;                                                     // Checks if an object hasn't been swapped yet then it will not interrupt.
                }

                currentItemDragged.transform.SetSiblingIndex
                (item.transform.GetSiblingIndex());                             // Swaps the place of two draggable objects if they meet during one of them being dragged at/onto another.
                
                itemToBeSwapped = null;                                         // Clears the status of objects are being swapped to avoid confusion.
            }
        }
    }
}