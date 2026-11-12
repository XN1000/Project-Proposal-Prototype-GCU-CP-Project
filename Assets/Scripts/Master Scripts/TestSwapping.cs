using System.Collections.Generic;
using UnityEngine;

public class TestSwapping : MonoBehaviour
{
    public List<TestDragging> items;
    public RectTransform currentItemDragged;

    void Start()
    {
        PopulateItems();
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
}