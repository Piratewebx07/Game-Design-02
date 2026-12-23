using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    InputAction moveAction;
    InputAction jumpAction;
    Rigidbody rb;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody>();
        Debug.Log("First commit Change");
    }

    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = new Vector2(move.x * speed, rb.linearVelocity.y);

        if (jumpAction.WasPressedThisFrame())
            rb.AddForce(Vector2.up * 5f, ForceMode.Impulse);
    }
}