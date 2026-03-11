using TMPro;
using UnityEngine;

public class TerminalController : MonoBehaviour
{
    [Header("References")]
    public FileSystemManager fileSystem;
    public CommandParser parser;
    public TerminalOutput output;

    public TMP_InputField inputField;
    private float lastTypeTime;

    void Start()
    {
        inputField.onSubmit.AddListener(HandleSubmit);
        inputField.onValueChanged.AddListener(delegate { PlayTypeSound(); });
        inputField.ActivateInputField();
    }

    private void PlayTypeSound()
    {
        if (Time.time - lastTypeTime > 0.05f)
        {
            AudioManager.Instance.PlayKeyboardTyping();
            lastTypeTime = Time.time;
        }
    }

    void HandleSubmit(string command)
    {
        output.PrintLine("> " + command + "\n");

        parser.Parse(command);

        inputField.text = "";
        inputField.ActivateInputField();
    }

}