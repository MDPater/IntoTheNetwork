using UnityEngine;

public abstract class FileSystemNode : ScriptableObject
{
    public string nodeName;
    public string id; // unique identifier

    [Header("Runtime Flags")]
    public bool isHidden;
    public bool isLocked;
    public bool isDecrypted;

    [Header("Default State")]
    public bool defaultHidden;
    public bool defaultLocked;
    public bool defaultDecrypted;

    public void ResetState()
    {
        isHidden = defaultHidden;
        isLocked = defaultLocked;
        isDecrypted = defaultDecrypted;
    }
}