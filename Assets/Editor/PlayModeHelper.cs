using UnityEditor;
using UnityEngine;

public class PlayModeHelper : MonoBehaviour
{
    [MenuItem("Game/Enter Play Mode")]
    public static void EnterPlayMode()
    {
        Debug.Log("[PlayModeHelper] Entering Play Mode...");
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Game/Force Recompile")]
    public static void ForceRecompile()
    {
        Debug.Log("[PlayModeHelper] Forcing recompilation...");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    [MenuItem("Game/Stop Play Mode")]
    public static void StopPlayMode()
    {
        Debug.Log("[PlayModeHelper] Stopping Play Mode...");
        EditorApplication.isPlaying = false;
    }
}
