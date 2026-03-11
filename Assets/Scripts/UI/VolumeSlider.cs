using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI valueText;
    public AudioMixer mixer; // assign your AudioMixer
    public string parameterName; // "MasterVolume", "AmbientVolume", etc.

    void Start()
    {
        // Initialize slider value from PlayerPrefs
        float saved = PlayerPrefs.GetFloat(parameterName, 0.8f);
        slider.value = saved;
        SetVolume(saved);

        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        // Update AudioMixer in dB
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        mixer.SetFloat(parameterName, dB);

        // Update Value Text
        valueText.text = Mathf.RoundToInt(value * 100f).ToString() + "%";

        // Save setting
        PlayerPrefs.SetFloat(parameterName, value);
    }
}