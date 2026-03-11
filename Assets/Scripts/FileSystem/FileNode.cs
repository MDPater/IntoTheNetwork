using UnityEngine;

public enum FileType
{
    Text,
    Image,
    Audio,
    Executable
}

[CreateAssetMenu(menuName = "mxOS/File")]
public class FileNode : FileSystemNode
{
    public FileType fileType;

    public string progressionFlag;

    [TextArea(5, 20)]
    public string textContent;

    public AudioClip audioClip;
    public Sprite image;
}
