using UnityEngine;

public class Powerup1 : MonoBehaviour
{
    PlayerMovement thePlayer;

    void Start()
    {
        thePlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            thePlayer.jumpStrength = 11.6f;
        }
    }
}