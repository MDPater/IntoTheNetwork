using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TerminalOutput : MonoBehaviour
{
    public TMP_Text outputText;

    public ScrollRect scrollRect;
    const int maxLines = 200;
    private StringBuilder terminalBuffer = new StringBuilder();

    public void PrintLine(string line)
    {
        terminalBuffer.AppendLine(line);

        var lines = terminalBuffer.ToString().Split('\n');
        if (lines.Length > maxLines)
        {
            terminalBuffer.Clear();
            for (int i = lines.Length - maxLines; i < lines.Length; i++)
                terminalBuffer.AppendLine(lines[i]);
        }

        outputText.text = terminalBuffer.ToString();

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    public void Clear()
    {
        terminalBuffer.Clear();
        outputText.text = "";
    }
}