using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChatEvent", menuName = "Chat/Chat Event")]
public class ChatEvent : ScriptableObject
{
    public string eventID;
    public List<ChatMessage> messages;
}
