using System.Collections;
using TMPro;
using UnityEngine;

public class TerminalBoot : MonoBehaviour
{
    public TextMeshProUGUI outputText;
    public TextMeshProUGUI playBtn;
    public TextMeshProUGUI optionsBtn;
    public TextMeshProUGUI quitBtn;

    public string[] bootLines = {
        "> Initializing system...",
        "> Loading modules...",
        "> Checking network...",
        "> Welcome to NeuroDyne Terminal v1.2"
    };
    public float delayBetweenLines = 0.5f;

    void Start()
    {
        HideBTN();
        StartCoroutine(PlayBootSequence());
    }

    void HideBTN()
    {
        playBtn.enabled = false;
        optionsBtn.enabled = false;
        quitBtn.enabled = false;
    }

    void ShowBTN()
    {
        outputText.text = "";
        playBtn.enabled = true;
        optionsBtn.enabled = true;
        quitBtn.enabled = true;
    }

    IEnumerator PlayBootSequence()
    {
        outputText.text = ""; // Clear at start
        foreach (string line in bootLines)
        {
            outputText.text += line + "\n";
            yield return new WaitForSeconds(delayBetweenLines);
        }

        ShowBTN();
    }
}