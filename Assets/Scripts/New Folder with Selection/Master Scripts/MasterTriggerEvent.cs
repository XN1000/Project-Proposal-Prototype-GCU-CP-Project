using UnityEngine;

public class MasterTriggerEvent : MonoBehaviour
{
    private bool masterTriggered = false;

    private GameObject masterPlatform1;

    private GameObject masterPlatform2;

    private GameObject masterPlatform3;

    private GameObject masterPlatform4;

    private GameObject masterPlatform5;


    void Start()
    {
        masterPlatform1 = GameObject.FindGameObjectWithTag("MasterPlatform");
        masterPlatform2 = GameObject.FindGameObjectWithTag("MasterPlatform2");
        masterPlatform3 = GameObject.FindGameObjectWithTag("MasterPlatform3");
        masterPlatform4 = GameObject.FindGameObjectWithTag("MasterPlatform4");
        masterPlatform5 = GameObject.FindGameObjectWithTag("MasterPlatform5");
    }

    void Update()
    {
        MasterPlatformTrigger();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player2Trigger"))
        {
            masterTriggered = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player2Trigger"))
        {
            masterTriggered = false;
        }
    }

    void MasterPlatformTrigger()
    {
        if (masterTriggered)
        {
            masterPlatform1.SetActive(true);
            masterPlatform2.SetActive(true);
            masterPlatform3.SetActive(true);
            masterPlatform4.SetActive(false);
            masterPlatform5.SetActive(false);
        }
        else
        {
            masterPlatform1.SetActive(false);
            masterPlatform2.SetActive(false);
            masterPlatform3.SetActive(false);
            masterPlatform4.SetActive(true);
            masterPlatform5.SetActive(true);
        }
    }
}