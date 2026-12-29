using UnityEditor;
using UnityEngine;

/// <summary>
/// One-time script to create the MainMenu scene. Delete after use.
/// </summary>
public class RunCreateMainMenu
{
    [MenuItem("Tools/Create MainMenu (One-Time)")]
    public static void Run()
    {
        CreateMainMenuScene.CreateScene();
        Debug.Log("[RunCreateMainMenu] MainMenu scene created");
    }
}
