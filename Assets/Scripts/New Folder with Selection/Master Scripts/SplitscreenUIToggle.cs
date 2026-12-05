using UnityEngine;

public class SplitscreenUIToggle : MonoBehaviour
{
    public bool toggleSplitScreenMoving = false;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ToggleSplitScreenRearrangement()
    {
        toggleSplitScreenMoving = !toggleSplitScreenMoving;
    }
}