using UnityEditor;
using UnityEngine;
using System.IO;

public class PlayModeTester : EditorWindow
{
    [MenuItem("Tools/Play Mode Test (6 sec)")]
    public static void RunTest()
    {
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
            EditorUtility.DisplayDialog("Play Mode", "Exited play mode.", "OK");
            return;
        }
        EditorApplication.isPlaying = true;
        EditorApplication.update += ScheduleExit;
    }

    private static void ScheduleExit()
    {
        EditorApplication.update -= ScheduleExit;
        EditorApplication.delayCall += ExitAndCapture;
    }

    private static void ExitAndCapture()
    {
        // Wait for errors to surface
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
                EditorUtility.DisplayDialog("Play Mode Test", "Exited play mode. Check Editor.log for errors.", "OK");
            }
        };
    }
}
