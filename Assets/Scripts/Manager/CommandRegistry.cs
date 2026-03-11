using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommandRegistry : MonoBehaviour
{
    public TerminalOutput output;
    public TextMeshProUGUI directoryText;
    public FileSystemManager fileSystem;
    public ProgressionManager progression;

    private Dictionary<string, System.Action<string[]>> commands;
    private HashSet<string> unlockedCommands;

    void Awake()
    {
        unlockedCommands = new HashSet<string>()
        {
            "ls",
            "cd",
            "open",
            "help",
            "clear"
        };

        commands = new Dictionary<string, System.Action<string[]>>
        {
            { "ls", Ls },
            { "cd", Cd },
            { "open", Open },
            { "help", Help },
            { "clear", Clear },
            { "recover",  Recover},
            { "mount", Clear }
        };
    }

    void UpdateDirectoryUI()
    {
        directoryText.text = fileSystem.GetCurrentPath();
    }

    public void Execute(string commandName, string[] args)
    {
        if (!commands.ContainsKey(commandName))
        {
            output.PrintLine("Command not recognized.");
            return;
        }

        if (!unlockedCommands.Contains(commandName))
        {
            output.PrintLine("Access denied.");
            return;
        }

        commands[commandName].Invoke(args);
    }
    public void UnlockCommand(string command)
    {
        unlockedCommands.Add(command);
    }


    void Ls(string[] args)
    {
        List<FileSystemNode> contents = fileSystem.GetCurrentDirectoryContents();

        foreach (var node in contents)
        {
            if (!node.isHidden)
            {
                if (node.isLocked)
                {
                    output.PrintLine("<LOCKED> " + node.nodeName);
                }
                else
                {
                    if (node is FolderNode)
                        output.PrintLine("<DIR> " + node.nodeName);
                    else
                        output.PrintLine("      " + node.nodeName);
                }
            }
        }
    }

    void Cd(string[] args)
    {
        if (args.Length == 0)
        {
            output.PrintLine("Usage: cd <foldername>");
            return;
        }

        bool changed = fileSystem.ChangeDirectory(args[0]);
        if (!changed)
            output.PrintLine("Directory not found.");

        UpdateDirectoryUI();
    }

    void Open(string[] args)
    {
        if (args.Length == 0)
        {
            output.PrintLine("Usage: open <filename>");
            return;
        }

        var file = fileSystem.GetFile(args[0]);

        if (file == null || file.isLocked)
        {
            output.PrintLine("File not found.");
            return;
        }

        if (!string.IsNullOrEmpty(file.progressionFlag))
        {
            progression.SetFlag(file.progressionFlag);
        }

        output.PrintLine(file.textContent);
    }

    void Help(string[] args)
    {
        foreach (var cmd in unlockedCommands)
            output.PrintLine(cmd);
    }

    void Clear(string[] args)
    {
        output.Clear();
        output.PrintLine("AURELIUS DYNAMICS ::SECURE ENVIRONMENT");
        output.PrintLine("Monitoring Status: ACTIVE");
        output.PrintLine("Session ID: 17 - 442 - B");
        output.PrintLine("");
        output.PrintLine("Welcome back, Employee.");
        output.PrintLine("");
        output.PrintLine("Basic commands:");
        output.PrintLine("ls                 Display directory contents");
        output.PrintLine("cd <folder>        Enter directory");
        output.PrintLine("cd ..              Exit directory");
        output.PrintLine("open <file>        Access file");
        output.PrintLine("clear              Clear Terminal Text");
        output.PrintLine("");
        output.PrintLine("");
        output.PrintLine("Unauthorized commands will be recorded.");
        output.PrintLine("Productivity compliance expected.");
    }

    void Recover(string[] args)
    {
        if (args.Length == 0)
        {
            output.PrintLine("Usage: recover <filename>");
            return;
        }

        var file = fileSystem.GetNode(args[0]);

        if (file == null || !file.isLocked)
        {
            output.PrintLine("File not found.");
            return;
        }

        file.isLocked = false;

        output.PrintLine("Unlocked: " + file.nodeName);
        Ls(args);
    }
}
