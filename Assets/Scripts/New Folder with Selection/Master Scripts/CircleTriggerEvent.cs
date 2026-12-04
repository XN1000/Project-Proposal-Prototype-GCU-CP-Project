using UnityEngine;

public class CircleTriggerEvent : MonoBehaviour
{
    private bool circleTriggered = false;

    private GameObject circlePlatform;


    void Start()
    {
        circlePlatform = GameObject.FindGameObjectWithTag("CirclePlatform");
    }

    void Update()
    {
        CirclePlatformTrigger();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player3Trigger"))
        {
            circleTriggered = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player3Trigger"))
        {
            circleTriggered = false;
        }
    }

    void CirclePlatformTrigger()
    {
        if (circleTriggered)
        {
            circlePlatform.SetActive(true);
        }
        else
        {
            circlePlatform.SetActive(false);
        }
    }
}