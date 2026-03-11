using UnityEngine;

public class CommandParser : MonoBehaviour
{
    public CommandRegistry registry;

    public void Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;

        string[] parts = input.Split(' ');

        string commandName = parts[0].ToLower();

        string[] args = new string[parts.Length - 1];
        for (int i = 1; i < parts.Length; i++)
            args[i - 1] = parts[i];

        registry.Execute(commandName, args);
    }
}
