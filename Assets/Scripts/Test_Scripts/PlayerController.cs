using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Player Movements")]
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private float reverseSpeed = 1.0f;
    [SerializeField] private float rotationSpeed = 100f;
    
    // Rotation and translation movements separation
    private float moveInput;
    private float turnInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;
        moveInput = 0f;
        turnInput = 0f;

        if (kb.FindKeyOnCurrentKeyboardLayout("q").isPressed || kb.leftArrowKey.isPressed) turnInput = -1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("d").isPressed || kb.rightArrowKey.isPressed) turnInput = 1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("z").isPressed || kb.upArrowKey.isPressed) moveInput = 1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("s").isPressed || kb.downArrowKey.isPressed) moveInput = -1f;
    }

    // Physics Handler
    private void FixedUpdate()
    {
        // Choose forward or reverse speed
        float currentSpeed;
        if (moveInput >= 0f) currentSpeed = speed;
        else currentSpeed = reverseSpeed;

        // Move in the direction the player is facing
        Vector3 movementDirection = transform.forward * moveInput;
        rb.AddForce(movementDirection * currentSpeed, ForceMode.VelocityChange);

        // Rotate while moving
        if (moveInput != 0f && turnInput != 0f) // You can't rotate without moving
        {
            float turnAmount = turnInput * rotationSpeed * Time.deltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
    }
}
