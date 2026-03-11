using TMPro;
using UnityEngine;

public class TerminalInputHandler : MonoBehaviour
{
    [Header("Terminal Systems")]
    public TMP_InputField terminalInput;
    public ScrollController scrollController;

    [HideInInspector]
    public bool isFocused = false;

    private void Awake()
    {
        if (terminalInput == null)
            Debug.LogWarning("TMP_InputField not assigned!", this);

        // Optional: ensure TMP handles input
        terminalInput.shouldHideMobileInput = true;
    }

    public void ActivateTerminal()
    {
        isFocused = true;
        if (terminalInput != null)
        {
            scrollController.enabled = true;
            terminalInput.text = "";
            terminalInput.ActivateInputField();
        }

        // Subscribe to Enter/Submit
        terminalInput.onSubmit.AddListener(OnSubmit);
    }

    public void DeactivateTerminal()
    {
        isFocused = false;
        if (terminalInput != null)
        {
            scrollController.enabled = false;
            terminalInput.text = "";
            terminalInput.DeactivateInputField();
        }

        // Unsubscribe to avoid duplicate calls
        terminalInput.onSubmit.RemoveListener(OnSubmit);
    }

    private void OnSubmit(string text)
    {
        Debug.Log("User entered: " + text);

        // Do your command handling here
        terminalInput.text = "";
        terminalInput.ActivateInputField();
    }
}