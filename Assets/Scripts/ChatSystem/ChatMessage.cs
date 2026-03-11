using UnityEngine;

[System.Serializable]
public class ChatMessage
{
    public string sender;
    [TextArea(2, 6)]
    public string message;
    public float delayAfterMessage = 1.5f;
}
