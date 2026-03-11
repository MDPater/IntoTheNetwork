using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "mxOS/Folder")]
public class FolderNode : FileSystemNode
{
    public List<FileSystemNode> children = new List<FileSystemNode>();

    [HideInInspector]
    public FolderNode parent;
}
