using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    public Image fadeImage;
    public TMP_Text messageText;

    public float fadeSpeed = 1.5f;

    public string endMessage =
        "THANK YOU FOR PLAYING\r\n\r\n" +
        "This is an early alpha build.\r\n" +
        "Your feedback helps improve the game.\r\n\r\n" +
        "Report bugs or thoughts on Itch.io\r\n" +
        "\r\n\r\n" +
        "— Max";

    void Start()
    {
        fadeImage.color = new Color(0, 0, 0, 1);
        messageText.alpha = 0;

        StartCoroutine(FadeFromBlack());
    }

    public IEnumerator FadeFromBlack()
    {

        float t = 1;

        while (t > 0)
        {
            t -= Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, t);
            yield return null;
        }
    }

    public IEnumerator FadeToBlack()
    {
        messageText.alpha = 0;

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, t);
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);

        messageText.text = endMessage;
        messageText.alpha = 1;

        yield return new WaitForSeconds(15f);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Menu");
    }
}
