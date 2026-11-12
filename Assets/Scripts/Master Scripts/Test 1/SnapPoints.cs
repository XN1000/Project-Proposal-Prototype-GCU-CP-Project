using System.Collections.Generic;
using UnityEngine;

public class SnapPoints : MonoBehaviour
{
    public List <Transform> snapPoints;
    public List <Draggables> draggableObjects;
    private float snappingRange = 10f;

    void Start()
    {
        foreach (Draggables draggable in draggableObjects)
        {
            draggable.dragEndCallback = OnDragEnd;
        }
    }

    public void OnDragEnd(Draggables draggable)
    {
        float closestDist = -1;
        Transform closestSnapPoint = null;

        foreach (Transform snapPoint in snapPoints)
        {
            float currentDist = Vector2.Distance(draggable.transform.localPosition, snapPoint.localPosition);
            if (closestSnapPoint == null || currentDist < closestDist)
            {
                closestSnapPoint = snapPoint;
                closestDist = currentDist;
            }
        }

        if(closestSnapPoint != null && closestDist <= snappingRange)
        {
            draggable.transform.localPosition = closestSnapPoint.localPosition;
        }
    }
}