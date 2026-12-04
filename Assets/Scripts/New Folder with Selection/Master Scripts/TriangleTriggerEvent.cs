using UnityEngine;

public class TriangleTriggerEvent : MonoBehaviour
{
    private bool triangleTriggered = false;

    private GameObject trianglePlatform1;

    private GameObject trianglePlatform2;


    void Start()
    {
        trianglePlatform1 = GameObject.FindGameObjectWithTag("TrianglePlatform");
        trianglePlatform2 = GameObject.FindGameObjectWithTag("TrianglePlatform2");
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
            trianglePlatform1.SetActive(true);
            trianglePlatform2.SetActive(false);
        }
        else
        {
            trianglePlatform1.SetActive(false);
            trianglePlatform2.SetActive(true);
        }
    }
}