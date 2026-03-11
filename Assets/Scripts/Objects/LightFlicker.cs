using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light pointLight;

    [Header("Intensity Settings")]
    public float lowIntensity = 0f;
    public float highIntensity = 2f;

    [Header("Timing")]
    public float interval = 1f; // flicker every X seconds
    public float flickerDuration = 0.1f;

    private float timer;
    private bool flickering;

    private void Start()
    {
        if (pointLight == null)
            pointLight = GetComponent<Light>();

        timer = interval;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (!flickering && timer <= 0)
            StartCoroutine(Flicker());
    }

    private System.Collections.IEnumerator Flicker()
    {
        flickering = true;

        pointLight.intensity = highIntensity;
        yield return new WaitForSeconds(flickerDuration);

        pointLight.intensity = lowIntensity;
        timer = interval;   // restart interval
        flickering = false;
    }
}
