using UnityEngine;

public class CircleTriggerEvent : MonoBehaviour
{
    private bool circleTriggered = false;

    private GameObject circlePlatform1;

    private GameObject circlePlatform2;


    void Start()
    {
        circlePlatform1 = GameObject.FindGameObjectWithTag("CirclePlatform");
        circlePlatform2 = GameObject.FindGameObjectWithTag("CirclePlatform2");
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
            circlePlatform1.SetActive(true);
            circlePlatform2.SetActive(false);
        }
        else
        {
            circlePlatform1.SetActive(false);
            circlePlatform2.SetActive(true);
        }
    }
}