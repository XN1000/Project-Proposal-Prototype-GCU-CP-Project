using UnityEngine;

public class SplitscreenUIToggle : MonoBehaviour
{
    public bool toggleSplitScreenMoving = false;

    public GameObject toggleButton;


    void Start()
    {
        toggleButton.SetActive(false);
    }

    public void ToggleSplitScreenRearrangement()
    {
        toggleSplitScreenMoving = !toggleSplitScreenMoving;

        if (toggleSplitScreenMoving)
        {
            toggleButton.SetActive(true);
        }
        else
        {
            toggleButton.SetActive(false);
        }
    }
}