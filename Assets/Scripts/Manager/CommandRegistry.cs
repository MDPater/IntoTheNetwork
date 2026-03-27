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
        unlockedCommands = new HashSet<string>() { };

        commands = new Dictionary<string, System.Action<string[]>>
        {
            { "ls", Ls },
            { "cd", Cd },
            { "open", Open },
            { "help", Help },
            { "clear", Clear },
            { "recover",  Recover},
            { "decrypt", Decrypt }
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

    public void LockAllCommands()
    {
        unlockedCommands.Clear();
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
                else if (node.isDecrypted)
                {
                    output.PrintLine("<DECRYPTED> " + node.nodeName);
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

        string dir = args[0];

        // Handle cd ..
        if (dir == "..")
        {
            bool changed = fileSystem.ChangeDirectory("..");

            if (!changed)
                output.PrintLine("Already at root directory.");

            UpdateDirectoryUI();
            return;
        }

        // Normal directory change
        var file = fileSystem.GetNode(dir);

        if (file == null)
        {
            output.PrintLine("Directory not found.");
            return;
        }

        if (file.isLocked || file.isHidden || file.isDecrypted)
        {
            output.PrintLine("Access Denied.");
            return;
        }

        bool changedDir = fileSystem.ChangeDirectory(dir);

        if (!changedDir)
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

        if (file == null)
        {
            output.PrintLine("File not found.");
            return;
        }

        if (file.isLocked || file.isHidden || file.isDecrypted)
        {
            output.PrintLine("Access Denied.");
            return;
        }

        output.PrintLine(file.textContent);

        if (!string.IsNullOrEmpty(file.progressionFlag))
        {
            progression.SetFlag(file.progressionFlag);
        }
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
        output.PrintLine("help               Show all commands");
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

        if (file.isHidden || file.isDecrypted)
        {
            output.PrintLine("Access Denied");
            return;
        }

        file.isLocked = false;

        output.PrintLine("Unlocked: " + file.nodeName);
        Ls(args);
    }

    void Decrypt(string[] args)
    {
        if (args.Length == 0)
        {
            output.PrintLine("Usage: decrypt <filename>");
            return;
        }

        var file = fileSystem.GetNode(args[0]);

        if (file == null || !file.isDecrypted)
        {
            output.PrintLine("File not found.");
            return;
        }

        if (file.isHidden || file.isLocked)
        {
            output.PrintLine("Access Denied");
            return;
        }

        file.isDecrypted = false;

        output.PrintLine("Decrypted: " + file.nodeName);
        Ls(args);
    }
}
