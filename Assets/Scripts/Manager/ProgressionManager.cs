using System.Collections.Generic;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    [Header("External References")]
    public CommandRegistry registry;
    public ChatManager chatManager;
    public FileSystemManager fileManager;
    public ScreenFader screenFader;

    private HashSet<string> flags = new HashSet<string>();

    public int CurrentAct { get; private set; } = 1;

    void Start()
    {
        // Auto-bind CommandRegistry (same GameObject)
        if (registry == null)
            registry = GetComponent<CommandRegistry>();

        // Auto-find ChatManager in scene (lives on Terminal2System)
        if (chatManager == null)
            chatManager = FindObjectOfType<ChatManager>();
    }

    public void InitializeGame()
    {
        flags.Clear();

        CurrentAct = 1;

        Debug.Log("Game Initialized. Starting Act 1");

        SetupActOne();
    }

    private void SetupActOne()
    {
        screenFader.StartCoroutine(screenFader.FadeFromBlack());


        // Lock all commands first
        registry.LockAllCommands();

        //Unlock only basic commands
        registry.UnlockCommand("ls");
        registry.UnlockCommand("cd");
        registry.UnlockCommand("open");
        registry.UnlockCommand("help");
        registry.UnlockCommand("clear");



        //reset Files
        fileManager.ResetFileSystem();

        // Trigger opening chat
        if (chatManager != null)
            chatManager.TriggerChat("Act1_Intro");
    }

    // ================================
    // FLAG SYSTEM
    // ================================

    public void SetFlag(string flag)
    {
        if (flags.Contains(flag))
            return;

        flags.Add(flag);
        Debug.Log("Flag Set: " + flag);

        EvaluateProgression(flag);
    }

    public bool HasFlag(string flag)
    {
        return flags.Contains(flag);
    }

    // ================================
    // STORY LOGIC
    // ================================

    private void EvaluateProgression(string newFlag)
    {
        switch (newFlag)
        {
            case "RecoverCMD":
                UnlockCommand("recover");
                TriggerChat("Act1_RecoverCMD");
                break;


            case "DecryptCMD":
                UnlockCommand("decrypt");
                TriggerChat("Act1_DecryptCMD");
                CurrentAct = 2;
                break;

            case "END_ACT1":
                screenFader.StartCoroutine(screenFader.FadeToBlack());
                break;

            case "ENDING_GOOD":
                FindObjectOfType<GameManager>().TriggerGameWon();
                break;

            case "ENDING_BAD":
                FindObjectOfType<GameManager>().TriggerGameOver();
                break;
        }
    }

    // ================================
    // HELPERS
    // ================================

    private void UnlockCommand(string commandName)
    {
        if (registry != null)
            registry.UnlockCommand(commandName);
    }

    private void TriggerChat(string chatID)
    {
        if (chatManager != null)
            chatManager.TriggerChat(chatID);
    }
}
