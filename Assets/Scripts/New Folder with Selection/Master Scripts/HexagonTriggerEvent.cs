using UnityEngine;

public class HexagonTriggerEvent : MonoBehaviour
{
    private bool hexagonTriggered = false;

    private GameObject hexagonPlatform;


    void Start()
    {
        hexagonPlatform = GameObject.FindGameObjectWithTag("HexagonPlatform");
    }

    void Update()
    {
        HexagonPlatformTrigger();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player4Trigger"))
        {
            hexagonTriggered = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player4Trigger"))
        {
            hexagonTriggered = false;
        }
    }

    void HexagonPlatformTrigger()
    {
        if (hexagonTriggered)
        {
            hexagonPlatform.SetActive(true);
        }
        else
        {
            hexagonPlatform.SetActive(false);
        }
    }
}