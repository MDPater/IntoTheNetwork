using UnityEngine;
using UnityEngine.InputSystem;

public class CamMovement : MonoBehaviour
{

    private PlayerInputActions input;
    private Vector2 lookInput;
    private float xRotation = 0f;

    [Header("Camera Settings")]
    public float sensitivity = 1f;
    public float verticalClamp = 80f;

    void Awake()
    {
        input = new PlayerInputActions();
    }

    void OnEnable()
    {
        input.Player.Look.performed += OnLook;
        input.Player.Look.canceled += OnLook;
        input.Enable();
    }

    void OnDisable()
    {
        input.Player.Look.performed -= OnLook;
        input.Player.Look.canceled -= OnLook;
        input.Disable();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }

    void Update()
    {
        Vector2 delta = lookInput * sensitivity * Time.deltaTime * 50f;

        // Vertical rotation (camera only)
        xRotation -= delta.y;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal rotation (rotate parent)
        if (transform.parent != null)
        {
            transform.parent.Rotate(Vector3.up * delta.x);
        }
    }
}
