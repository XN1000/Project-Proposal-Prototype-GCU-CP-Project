using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TMP_Text Player1ControlScheme;

    public TMP_Text Player2ControlScheme;

    public TMP_Text Player3ControlScheme;

    public TMP_Text Player4ControlScheme;

    public GameObject toggleButton;

    private bool uiEnabled = true;
    

    void Start()
    {
        toggleButton.SetActive(true);
    }

    void Update()
    {
        //ToggleUI();
    }

    public void ToggleUI()
    {
        /*if (Input.GetKeyDown(KeyCode.F1))
        {
            uiEnabled = !uiEnabled;
        }*/

        uiEnabled = !uiEnabled;

        if (uiEnabled)
        {
            Player1ControlScheme.enabled = true;
            Player2ControlScheme.enabled = true;
            Player3ControlScheme.enabled = true;
            Player4ControlScheme.enabled = true;
            toggleButton.SetActive(true);
        }
        else
        {
            Player1ControlScheme.enabled = false;
            Player2ControlScheme.enabled = false;
            Player3ControlScheme.enabled = false;
            Player4ControlScheme.enabled = false;
            toggleButton.SetActive(false);
        }
    }
}