using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rgdbdy;
    [SerializeField] private Transform groundChecking;
    [SerializeField] private LayerMask groundLayer;

    private float horizontalSpeed;          // Sideways movement speed value
    private float movementSpeed = 5f;       // Player base movement speed value
    public float jumpStrength = 5.0f;       // Player jump height value - default 5.0f
    private bool isFacingForward = true;    // Is the player facing forward (right)?


    void Update()
    {
        //horizontalSpeed = Input.GetAxisRaw("Horizontal");
        horizontalSpeed = Input.GetAxisRaw("Horizontal-Arrows");

        if (Input.GetButtonDown("Jump-Arrow") && IsOnGround())
        {
            rgdbdy.linearVelocity = new Vector2(rgdbdy.linearVelocity.x, jumpStrength);
        }

        if (Input.GetButtonUp("Jump-Arrow") && rgdbdy.linearVelocity.y > 0f)
        {
            rgdbdy.linearVelocity = new Vector2(rgdbdy.linearVelocity.x, rgdbdy.linearVelocity.y * 0.5f);
        }

        FlipMe();
    }


    void FixedUpdate()
    {
        rgdbdy.linearVelocity = new Vector2(horizontalSpeed * movementSpeed, rgdbdy.linearVelocity.y);
    }


    private bool IsOnGround()
    {
        return Physics2D.OverlapCircle(groundChecking.position, 0.15f, groundLayer);
    }


    private void FlipMe()
    {
        if (isFacingForward && horizontalSpeed < 0f || !isFacingForward && horizontalSpeed > 0f)
        {
            isFacingForward = !isFacingForward;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
