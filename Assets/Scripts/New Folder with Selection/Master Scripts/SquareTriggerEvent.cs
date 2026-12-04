using UnityEngine;

public class SquareTriggerEvent : MonoBehaviour
{
    private bool squareTriggered = false;

    private GameObject squarePlatform1;

    private GameObject squarePlatform2;


    void Start()
    {
        squarePlatform1 = GameObject.FindGameObjectWithTag("SquarePlatform");
        squarePlatform2 = GameObject.FindGameObjectWithTag("SquarePlatform2");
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
            squarePlatform1.SetActive(true);
            squarePlatform2.SetActive(true);
        }
        else
        {
            squarePlatform1.SetActive(false);
            squarePlatform2.SetActive(false);
        }
    }
}