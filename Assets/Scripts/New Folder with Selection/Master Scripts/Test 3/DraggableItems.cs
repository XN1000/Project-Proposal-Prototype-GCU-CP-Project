using System;
using UnityEngine;
using UnityEngine.EventSystems;

/*
    >>> THIS SCRIPT IS RESPONSIBLE FOR DRAGGABLE OBJECT MOVEMENT <<<
    >>> GUIDANCE USED FROM 'Code With K' AND 'Wild Cockatiel Games' ON YOUTUBE. <<<
*/

public class DraggableItems : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;       // Defines the RectTransform component as a variable for object movement/position.

    [SerializeField] private SwappingItems swapItem;            // Defines the item swapping script as a variable to recognise its functions.

    [SerializeField] private Vector2 screenEdge;                // Defines a Vector2 representative of a variable for the current screen width/height.

    [SerializeField] private float objectHalfPointX = 4.45f;    // Defines a float as variable that represents an offset X value for the screen constriction.

    [SerializeField] private float objectHalfPointY = 2.5f;     // Defines a float as variable that represents an offset Y value for the screen constriction.

    [SerializeField] private SplitscreenUIToggle splitscreenUIToggle;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();          // Recognises the RectTransform component in the script-attached object through the defined variable.
        swapItem = GetComponentInParent<SwappingItems>();       // Recognises the item swapping script through the defined varable.
        screenEdge = Camera.main.ScreenToWorldPoint
        (new Vector2(Screen.width, Screen.height));             // Converts the screen width and height values to a Vector2 values that can be used.
        splitscreenUIToggle = GameObject.
        FindGameObjectWithTag("SplitScreenToggle").
        GetComponent<SplitscreenUIToggle>();                    // Recognises the script from the split screen rearrangement UI button.
    }

    void Update()
    {
        ConstrictToScreen();                                    // Calls the ConstrictToScreen function.
    }

    public void ConstrictToScreen()
    {
        float clampX = Mathf.Clamp(rectTransform.position.x,
        -screenEdge.x + objectHalfPointX,
        screenEdge.x - objectHalfPointX);                       // Calculates the limit of where objects cannot move beyond the screen width.

        float clampY = Mathf.Clamp(rectTransform.position.y,
        -screenEdge.y + objectHalfPointY,
        screenEdge.y - objectHalfPointY);                       // Calculates the limit of where objects cannot move beyond the screen height.

        Vector2 objectPos = rectTransform.position;             // Sets the current object position to the
        objectPos.x = clampX;                                   // Limits where objects can move within the screen width so that they cannot move outside of it.
        objectPos.y = clampY;                                   // Limits where objects can move within the screen height so that they cannot move outside of it.
        rectTransform.position = objectPos;                     // Enforces the above limitations on the object's position, should they meet the screen edges.
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (splitscreenUIToggle.toggleSplitScreenMoving == true)
        {
            swapItem.SetDraggedItem(rectTransform);             // Calls the SetDraggedItem function and uses it to track object position when the mouse is interacting with it.
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (splitscreenUIToggle.toggleSplitScreenMoving == true)
        {
            rectTransform.anchoredPosition += eventData.delta;  // Manipulates the position of the script-attached object by making it follow mouse movement whilst dragged.
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (splitscreenUIToggle.toggleSplitScreenMoving == true)
        {
            swapItem.NullifyDraggedItem();                      // Calls the NullifyDraggedItem function and uses it to stop tracking object position when the mouse stops interacting with it.
        }
    }
}