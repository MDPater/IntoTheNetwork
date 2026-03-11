using System.Collections;
using UnityEngine;

public class PowerBlackout : MonoBehaviour
{
    public Light pointLight; // Assign your Point Light in the Inspector

    [Header("Blackout Settings")]
    public float minOnTime = 30f;  // Minimum time the light stays on
    public float maxOnTime = 120f; // Maximum time the light stays on
    public float minOffTime = 5f;  // Minimum blackout duration
    public float maxOffTime = 30f; // Maximum blackout duration

    void Start()
    {
        if (pointLight == null)
            pointLight = GetComponent<Light>();

        StartCoroutine(BlackoutLoop());
    }

    IEnumerator BlackoutLoop()
    {
        while (true)
        {
            // Light is ON
            AudioManager.Instance.PlayLightBreaker();
            pointLight.enabled = true;

            // Wait a random time before turning it off
            float onTime = Random.Range(minOnTime, maxOnTime);
            yield return new WaitForSeconds(onTime);

            // Turn off light
            AudioManager.Instance.PlayLightBreaker();
            pointLight.enabled = false;

            // Wait a random blackout duration
            float offTime = Random.Range(minOffTime, maxOffTime);
            yield return new WaitForSeconds(offTime);
        }
    }
}
