using UnityEngine;

public class PlatformTriggers : MonoBehaviour
{
    private bool squareTriggered = false;

    /*[SerializeField] private bool triangleTriggered = false;

    [SerializeField] private bool circleTriggered = false;

    [SerializeField] private bool hexagonTriggered = false;*/

    private GameObject squarePlatform;

    /*public GameObject trianglePlatform;

    public GameObject circlePlatform;

    public GameObject hexagonPlatform;*/


    void Start()
    {
        squarePlatform = GameObject.FindGameObjectWithTag("SquarePlatform");
        //trianglePlatform = GameObject.FindGameObjectWithTag("TrianglePlatform");
        //circlePlatform = GameObject.FindGameObjectWithTag("CirclePlatform");
        //hexagonPlatform = GameObject.FindGameObjectWithTag("HexagonPlatform");
    }

    void Update()
    {
        SquarePlatformTrigger();

        /*TrianglePlatformTrigger();

        CirclePlatformTrigger();

        HexagonPlatformTrigger();*/
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1Trigger"))
        {
            squareTriggered = true;
        }
        /*if (other.CompareTag("Player2Trigger"))
        {
            triangleTriggered = true;
        }
        if (other.CompareTag("Player3Trigger"))
        {
            circleTriggered = true;
        }
        if (other.CompareTag("Player4Trigger"))
        {
            hexagonTriggered = true;
        }*/
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player1Trigger"))
        {
            squareTriggered = false;
        }
        /*if (other.CompareTag("Player2Trigger"))
        {
            triangleTriggered = false;
        }
        if (other.CompareTag("Player3Trigger"))
        {
            circleTriggered = false;
        }
        if (other.CompareTag("Player4Trigger"))
        {
            hexagonTriggered = false;
        }*/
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

    /*void TrianglePlatformTrigger()
    {
        if (triangleTriggered)
        {
            Debug.Log("triangle triggered");
            trianglePlatform.SetActive(true);
        }
        else
        {
            trianglePlatform.SetActive(false);
        }
    }

    void CirclePlatformTrigger()
    {
        if (circleTriggered)
        {
            Debug.Log("circle triggered");
            circlePlatform.SetActive(true);
        }
        else
        {
            circlePlatform.SetActive(false);
        }
    }

    void HexagonPlatformTrigger()
    {
        if (hexagonTriggered)
        {
            Debug.Log("hexagon triggered");
            hexagonPlatform.SetActive(true);
        }
        else
        {
            hexagonPlatform.SetActive(false);
        }
    }*/
}