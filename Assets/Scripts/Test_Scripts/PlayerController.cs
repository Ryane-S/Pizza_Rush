using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;

    [Header("Player Movements")]
    [SerializeField] private float speed = 1.0f;
    private Vector3 input;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;
        input = Vector3.zero;

        if (kb.FindKeyOnCurrentKeyboardLayout("q").isPressed || kb.leftArrowKey.isPressed) input.x = -1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("d").isPressed || kb.rightArrowKey.isPressed) input.x = 1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("z").isPressed || kb.upArrowKey.isPressed) input.z = 1f;
        if (kb.FindKeyOnCurrentKeyboardLayout("s").isPressed || kb.downArrowKey.isPressed) input.z = -1f;
    }

    // Physics Handler
    private void FixedUpdate()
    {
        rb.AddForce(input.normalized * speed, ForceMode.Force);
    }
}
