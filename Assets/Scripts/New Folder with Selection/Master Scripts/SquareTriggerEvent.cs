using UnityEngine;

public class SquareTriggerEvent : MonoBehaviour
{
    private bool squareTriggered = false;

    private GameObject squarePlatform;


    void Start()
    {
        squarePlatform = GameObject.FindGameObjectWithTag("SquarePlatform");
    }

    void Update()
    {
        SquarePlatformTrigger();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1Trigger"))
        {
            squareTriggered = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player1Trigger"))
        {
            squareTriggered = false;
        }
    }

    void SquarePlatformTrigger()
    {
        if (squareTriggered)
        {
            squarePlatform.SetActive(true);
        }
        else
        {
            squarePlatform.SetActive(false);
        }
    }
}