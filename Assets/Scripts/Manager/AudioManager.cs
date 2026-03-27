using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource ambientSource;
    public AudioSource ambientHallway;
    public AudioSource sfxSource;
    public AudioSource uiSource;
    public AudioSource keyBoard;

    [Header("Sfx Clips")]
    public AudioClip lightBreaker;

    [Header("Ambient Clips")]
    public AudioClip computerHum;
    public AudioClip hallway;

    [Header("UI Clips")]
    public AudioClip chatNotification;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayAmbient(computerHum);
        PlayHallway(hallway);

    }

    public void PlayLightBreaker()
    {
        sfxSource.PlayOneShot(lightBreaker);
    }

    public void PlayChatNotification()
    {
        uiSource.PlayOneShot(chatNotification);
    }

    public void PlayKeyboardTyping()
    {
        keyBoard.Play();
    }

    public void PlayAmbient(AudioClip clip)
    {
        ambientSource.clip = clip;
        ambientSource.loop = true;
        ambientSource.Play();
    }
    public void PlayHallway(AudioClip clip)
    {
        ambientHallway.clip = clip;
        ambientHallway.loop = true;
        ambientHallway.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
    public void PlayUI(AudioClip clip)
    {
        uiSource.PlayOneShot(clip);
    }

}
