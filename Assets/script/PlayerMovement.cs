using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Called by Player Input (Behavior: Send Messages) for the "Move" action
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // Called by Player Input (Behavior: Send Messages) for the "Jump" action
    public void OnJump(InputValue value)
    {
        //Debug.Log("Jump pressed! Grounded: " + isGrounded);
        if (value.isPressed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        // Set only horizontal velocity; keep Y so gravity and jump still work
        rb.linearVelocity = new Vector3(
            moveInput.x * moveSpeed,
            rb.linearVelocity.y,
            moveInput.y * moveSpeed);
    }

    // Reset jump when touching the floor or bridge again
    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
}