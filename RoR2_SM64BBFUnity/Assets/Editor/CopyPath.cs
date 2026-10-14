using UnityEditor;
using UnityEngine;

public static class CopyGameObjectPath
{
    [MenuItem("GameObject/Copy Path", false, 0)]
    private static void CopyPath()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
            return;

        string path = GetGameObjectPath(selected);
        EditorGUIUtility.systemCopyBuffer = path;
        Debug.Log($"Copied path to clipboard: {path}");
    }

    [MenuItem("GameObject/Copy Path", true)]
    private static bool CopyPathValidate()
    {
        return Selection.activeGameObject != null;
    }

    private static string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform current = obj.transform.parent;

        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }

        return path;
    }
}