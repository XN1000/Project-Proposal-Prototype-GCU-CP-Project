using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItems : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;       // Defines the RectTransform component as a variable for object movement/position.

    [SerializeField] private SwappingItems swapItem;            // Defines the item swapping script as a variable to recognise its functions.

    [SerializeField] private Vector2 screenEdge;                // Defines a Vector 2 representative of a variable for the current screen width/height.

    [SerializeField] private float objectHalfPointX = 4.45f;    // 

    [SerializeField] private float objectHalfPointY = 2.5f;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();          // Recognises the RectTransform component in the script-attached object through the defined variable.
        swapItem = GetComponentInParent<SwappingItems>();       // Recognises the item swapping script through the defined varable.
        screenEdge = Camera.main.ScreenToWorldPoint
        (new Vector2(Screen.width, Screen.height));             // 
    }

    void Update()
    {
        ConstrictToScreen();                                    // Calls the ConstrictToScreen function.
    }

    public void ConstrictToScreen()
    {
        float clampX = Mathf.Clamp(rectTransform.position.x,
        -screenEdge.x + objectHalfPointX,
        screenEdge.x - objectHalfPointX);                       // Limits object from moving beyond the screen width values.

        float clampY = Mathf.Clamp(rectTransform.position.y,
        -screenEdge.y + objectHalfPointY,
        screenEdge.y - objectHalfPointY);                       // Limits object from moving beyond the screen height values.

        Vector2 objectPos = rectTransform.position;             //
        objectPos.x = clampX;                                   //
        objectPos.y = clampY;                                   //
        rectTransform.position = objectPos;                     //
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        swapItem.SetDraggedItem(rectTransform);                 // Calls the SetDraggedItem function and uses it to track object position when the mouse is interacting with it.
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;      // Manipulates the position of the script-attached object by making it follow mouse movement whilst dragged.
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        swapItem.NullifyDraggedItem();                          // Calls the NullifyDraggedItem function and uses it to stop tracking object position when the mouse stops interacting with it.
    }
}