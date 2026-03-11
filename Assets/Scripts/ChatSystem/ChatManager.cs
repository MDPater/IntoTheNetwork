using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatManager : MonoBehaviour
{
    public Terminal2Output output;

    public List<ChatEvent> allEvents;
    private HashSet<string> triggeredEvents = new HashSet<string>();

    public void TriggerChat(string eventID)
    {
        if (triggeredEvents.Contains(eventID)) return;

        ChatEvent chatEvent = allEvents.Find(e => e.eventID == eventID);
        if (chatEvent != null)
        {
            triggeredEvents.Add(eventID);
            StartCoroutine(PlayChat(chatEvent));
        }
    }

    IEnumerator PlayChat(ChatEvent chatEvent)
    {
        foreach (var msg in chatEvent.messages)
        {
            DisplayMessage(msg.sender, msg.message);
            yield return new WaitForSeconds(msg.delayAfterMessage);
        }
    }

    void DisplayMessage(string sender, string message)
    {
        // Add message to UI text window
        AudioManager.Instance.PlayChatNotification();

        output.PrintLine("\n");
        output.PrintLine("> " + sender + ": " + "\n");
        output.PrintLine(message);
        output.PrintLine("------------------------------");
        Debug.Log(sender + ": " + message);
    }
}
