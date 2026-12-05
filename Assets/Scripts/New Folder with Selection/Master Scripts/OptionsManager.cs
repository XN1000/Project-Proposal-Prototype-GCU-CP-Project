using TMPro.EditorUtilities;
using UnityEngine;

public class OptionsManager : MonoBehaviour
{
    public GameObject optionsPanel;

    private bool optionsPanelEnabled = false;


    void Start()
    {
        optionsPanel.SetActive(false);
    }

    public void ToggleSettingsPanel()
    {
        optionsPanelEnabled = !optionsPanelEnabled;

        if (optionsPanelEnabled)
        {
            optionsPanel.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            optionsPanel.SetActive(false);
            Time.timeScale = 1;
        }
    }
}