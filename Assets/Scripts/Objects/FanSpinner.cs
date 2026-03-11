using UnityEngine;

public class FanSpinner : MonoBehaviour
{
    [Header("Speed Settings (Degrees Per Second)")]
    public float offSpeed = 0f;
    public float slowSpeed = 150f;
    public float mediumSpeed = 300f;
    public float fastSpeed = 500f;

    [Header("Acceleration")]
    public float accelerationRate = 3f;   // Higher = faster acceleration

    [Header("Wobble Settings")]
    public float wobbleAmount = 1.5f;     // Degrees of wobble
    public float wobbleSpeed = 10f;       // How fast the wobble oscillates

    private float targetSpeed = 0f;
    private float currentSpeed = 0f;

    void Start()
    {
        // Start spinning at medium speed automatically
        targetSpeed = slowSpeed;
    }

    void Update()
    {
        // Smooth acceleration/deceleration
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * accelerationRate);

        // Base rotation (spin around Y axis)
        transform.Rotate(Vector3.forward * currentSpeed * Time.deltaTime);

        // Random wobble (subtle PSX jitter)
        float wobbleX = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;
        float wobbleZ = Mathf.Cos(Time.time * wobbleSpeed * 0.7f) * wobbleAmount;

        transform.localRotation *= Quaternion.Euler(wobbleX * Time.deltaTime, 0, wobbleZ * Time.deltaTime);
    }

    public void SetOff()
    {
        targetSpeed = offSpeed;
    }

    public void SetSlow()
    {
        targetSpeed = slowSpeed;
    }

    public void SetMedium()
    {
        targetSpeed = mediumSpeed;
    }

    public void SetFast()
    {
        targetSpeed = fastSpeed;
    }
}
