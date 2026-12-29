using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds a browser-playable WebGL copy of the game into build/web.
// Menu: Tools > RogueBoard > Build WebGL Playtest Build
// CLI:  Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod BuildWebGL.Build
public static class BuildWebGL
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string TemplateName = "RogueBoard";
    const string OutputDir = "build/web";

    [MenuItem("Tools/RogueBoard/Build WebGL Playtest Build")]
    public static void Build()
    {
        if (!File.Exists(ScenePath))
            throw new Exception("[BuildWebGL] Missing scene: " + ScenePath);

        // WebGL settings that make the build work on any static host (no special headers needed)
        // and keep saves persisted in the browser.
        PlayerSettings.WebGL.template = "PROJECT:" + TemplateName;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;
        PlayerSettings.WebGL.dataCaching = true;
        AssetDatabase.SaveAssets();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new Exception("[BuildWebGL] Could not switch the active build target to WebGL.");
        }

        string output = Path.GetFullPath(OutputDir);
        if (Directory.Exists(output)) Directory.Delete(output, true);
        Directory.CreateDirectory(output);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log(string.Format(
            "[BuildWebGL] Result: {0} | size: {1:F1} MB | time: {2:F0}s | output: {3}",
            summary.result, summary.totalSize / (1024f * 1024f), summary.totalTime.TotalSeconds, summary.outputPath));

        if (summary.result != BuildResult.Succeeded)
            throw new Exception("[BuildWebGL] Build failed: " + summary.result + " (" + summary.totalErrors + " errors)");

        if (!File.Exists(Path.Combine(output, "index.html")))
            throw new Exception("[BuildWebGL] Build finished but index.html is missing from " + output);
    }
}
