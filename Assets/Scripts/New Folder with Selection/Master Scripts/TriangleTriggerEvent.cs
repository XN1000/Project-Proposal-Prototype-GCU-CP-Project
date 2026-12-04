using UnityEngine;

public class TriangleTriggerEvent : MonoBehaviour
{
    private bool triangleTriggered = false;

    private GameObject trianglePlatform;


    void Start()
    {
        trianglePlatform = GameObject.FindGameObjectWithTag("TrianglePlatform");
    }

    void Update()
    {
        TrianglePlatformTrigger();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player2Trigger"))
        {
            triangleTriggered = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player2Trigger"))
        {
            triangleTriggered = false;
        }
    }

    void TrianglePlatformTrigger()
    {
        if (triangleTriggered)
        {
            trianglePlatform.SetActive(true);
        }
        else
        {
            trianglePlatform.SetActive(false);
        }
    }
}