using System;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;

public class PlayersOnlyLoveYouWhenTheyrePlaying : MonoBehaviour
{
    private Rigidbody2D riggybod;

    private Vector2 moveDir;

    [SerializeField] private float speed = 5.0f;

    void Start()
    {
        riggybod = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (moveDir.x > 0)
        {
            if (transform.localScale.x < 0)
            {
                Vector3 localScale = transform.localScale;
                localScale.x = MathF.Abs(localScale.x);
                transform.localScale = localScale;
            }   
        }
        else if (moveDir.x < 0)
        {
            if (transform.localScale.x > 0)
            {
                Vector3 localScale = transform.localScale;
                localScale.x = -MathF.Abs(localScale.x);
                transform.localScale = localScale;
            }
        }
    }

    void FixedUpdate()
    {
        if (moveDir.x != 0)
        {
            riggybod.linearVelocity = new Vector2 (moveDir.x * speed, riggybod.linearVelocity.y);
        }
        else riggybod.linearVelocity = new Vector2(0, riggybod.linearVelocity.y);
    }

    private void OnMove(InputValue input)
    {
        moveDir = input.Get<Vector2>();
    }
}