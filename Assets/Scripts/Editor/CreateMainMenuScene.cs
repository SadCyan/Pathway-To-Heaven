using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Editor-only tool to create the MainMenu scene and set up build settings.
/// </summary>
public static class CreateMainMenuScene
{
    [MenuItem("Tools/Create MainMenu Scene")]
    public static void CreateScene()
    {
        // Create new empty scene
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var newScene = EditorSceneManager.GetActiveScene();
        string scenePath = "Assets/Scenes/MainMenu.unity";

        // Create Camera
        var camera = new GameObject("Main Camera");
        camera.AddComponent<Camera>().backgroundColor = new Color(0.08f, 0.05f, 0.15f);
        camera.transform.position = new Vector3(0, 0, -10);

        // Create Canvas
        var canvasObj = new GameObject("Canvas");
        var canvasRect = canvasObj.AddComponent<RectTransform>();
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<GraphicRaycaster>();

        // CanvasScaler for mobile portrait
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 1f;

        canvasRect.anchorMin = Vector2.zero;
        canvasRect.anchorMax = Vector2.one;
        canvasRect.anchoredPosition = Vector2.zero;
        canvasRect.sizeDelta = Vector2.zero;

        // Background image
        var bg = canvasObj.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.05f, 0.15f, 1f);

        // Title
        CreateText(canvasRect, "TitleText", "ROGUE LEGEND", 64, Color.gold,
            new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.9f), new Vector2(0, -50f), new Vector2(600f, 100f));

        // Subtitle
        CreateText(canvasRect, "SubtitleText", "A Roguelike Auto-Battler", 28, new Color(0.8f, 0.7f, 1f),
            new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.9f), new Vector2(0, -120f), new Vector2(400f, 50f));

        // Play button
        var playBtn = CreateButton(canvasRect, "PlayButton", "PLAY", 48, new Color(0.8f, 0.7f, 0.2f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -100f), new Vector2(300f, 80f));

        // Settings button
        CreateButton(canvasRect, "SettingsButton", "SETTINGS", 32, new Color(0.3f, 0.3f, 0.4f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0f), new Vector2(250f, 60f));

        // Quit button
        CreateButton(canvasRect, "QuitButton", "QUIT", 28, new Color(0.5f, 0.2f, 0.2f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 100f), new Vector2(200f, 50f));

        // Add MainMenuManager script
        var managerObj = new GameObject("MainMenuManager");
        managerObj.AddComponent<MainMenuManager>();

        // Save scene
        EditorSceneManager.SaveScene(newScene, scenePath);
        Debug.Log("[CreateMainMenuScene] MainMenu scene created at " + scenePath);

        // Add scenes to build settings
        SetupBuildSettings();
    }

    public static void SetupBuildSettings()
    {
        var scenes = new[]
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"),
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity")
        };
        var buildSettings = EditorBuildSettings.scenes;
        System.Array.Resize(ref buildSettings, 2);
        buildSettings[0] = new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true);
        buildSettings[1] = new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true);
        EditorBuildSettings.scenes = buildSettings;
        Debug.Log("[CreateMainMenuScene] Build settings configured");
    }

    private static GameObject CreateText(RectTransform parent, string name, string text, int fontSize, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        var t = obj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.raycastTarget = false;

        return obj;
    }

    private static GameObject CreateButton(RectTransform parent, string name, string text, int fontSize, Color bgColor,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        var img = obj.AddComponent<Image>();
        img.color = bgColor;

        obj.AddComponent<Button>();

        var txtObj = new GameObject("ButtonText");
        txtObj.transform.SetParent(obj.transform);
        var txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.anchoredPosition = Vector2.zero;
        txtRect.sizeDelta = Vector2.zero;

        var t = txtObj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;

        return obj;
    }
}
