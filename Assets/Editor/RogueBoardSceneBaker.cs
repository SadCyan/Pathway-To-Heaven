using System.IO;
using RogueBoard;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Bakes the RogueBoard runtime-built UI into Assets/Scenes/SampleScene.unity so the
// scene can be opened, inspected and built into an APK like any normal Unity scene.
public static class RogueBoardSceneBaker
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string UiDir = "Assets/Resources/UI";

    [MenuItem("Tools/RogueBoard/Bake Scene")]
    public static void Bake()
    {
        Directory.CreateDirectory(UiDir);
        AssetDatabase.Refresh();

        EnsureRoundedAsset();
        EnsureLandscapeAssets();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera: the UI canvas is screen-space overlay, but a camera is still required.
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.09f, 0.07f, 0.15f);
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<UniversalAdditionalCameraData>();

        // Controller plus the fully built Canvas / EventSystem hierarchy.
        var controllerObject = new GameObject("GameController");
        var controller = controllerObject.AddComponent<GameController>();
        controller.BuildScreenForBake();

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new System.Exception("[RogueBoardSceneBaker] Failed to save " + ScenePath);

        EnsureBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[RogueBoardSceneBaker] Baked RogueBoard scene at " + ScenePath);
    }

    static void EnsureRoundedAsset()
    {
        string path = UiDir + "/Rounded.png";
        if (!File.Exists(path))
        {
            var texture = UIFactory.CreateRoundedTexture();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Vector4.one * 31f;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }

    static void EnsureLandscapeAssets()
    {
        for (int zone = 0; zone < 2; zone++)
        for (int i = 0; i < 3; i++)
        {
            string path = UiDir + "/" + (zone == 0 ? "Landscape" : "Rocky") + i + ".png";
            if (!File.Exists(path))
            {
                var texture = LandscapeView.CreateLayerTexture(zone, i);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }
    }

    static void EnsureBuildSettings()
    {
        // Only the RogueBoard scene is built; the old MainMenu scene stays in the project but is excluded.
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }
}
