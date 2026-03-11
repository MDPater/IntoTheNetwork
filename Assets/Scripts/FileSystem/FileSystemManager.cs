using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FileSystemManager : MonoBehaviour
{
    public FolderNode rootFolder;

    private FolderNode currentFolder;


    public FolderNode CurrentFolder => currentFolder;

    void Awake()
    {
        BuildParentReferences(rootFolder, null);
        currentFolder = rootFolder;
    }

    public void ResetFileSystem()
    {
        if (rootFolder == null)
        {
            Debug.LogWarning("Root node is not assigned.");
            return;
        }

        ResetNodeRecursive(rootFolder);
        Debug.Log("File system reset to default state.");
    }

    private void ResetNodeRecursive(FileSystemNode node)
    {
        if (node == null) return;

        node.ResetState();

        if (node is FolderNode folder)
        {
            foreach (var child in folder.children)
            {
                ResetNodeRecursive(child);
            }
        }
    }

    void BuildParentReferences(FolderNode folder, FolderNode parent)
    {
        folder.parent = parent;

        foreach (var child in folder.children)
        {
            if (child is FolderNode childFolder)
            {
                BuildParentReferences(childFolder, folder);
            }
        }
    }

    // =========================
    // Navigation
    // =========================

    public bool ChangeDirectory(string folderName)
    {
        if (folderName == "..")
        {
            if (currentFolder.parent != null)
            {
                currentFolder = currentFolder.parent;
                return true;
            }
            return false;
        }

        var target = currentFolder.children
            .OfType<FolderNode>()
            .FirstOrDefault(f => f.nodeName.ToLower() == folderName.ToLower());

        if (target != null)
        {
            currentFolder = target;
            return true;
        }

        return false;
    }

    public List<FileSystemNode> GetCurrentDirectoryContents()
    {
        return currentFolder.children;
    }

    public FileNode GetFile(string fileName)
    {
        return currentFolder.children
            .OfType<FileNode>()
            .FirstOrDefault(f => f.nodeName.ToLower() == fileName.ToLower());
    }

    public string GetCurrentPath()
    {
        string path = "";
        FolderNode temp = currentFolder;

        while (temp != null)
        {
            path = "\\" + temp.nodeName + path;
            temp = temp.parent;
        }

        return "HOME:" + path + ">";
    }

    public FileSystemNode GetNode(string node)
    {
        return currentFolder.children
            .OfType<FileSystemNode>()
            .FirstOrDefault(f => f.nodeName.ToLower() == node.ToLower());
    }
}