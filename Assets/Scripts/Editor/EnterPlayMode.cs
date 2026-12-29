using UnityEditor;
using UnityEngine;

public class EnterPlayMode : EditorWindow
{
    [MenuItem("Tools/Enter Play Mode")]
    public static void Enter()
    {
        EditorApplication.isPlaying = true;
    }
}
