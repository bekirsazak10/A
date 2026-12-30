using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAndroid
{
    [MenuItem("Build/Build Android APK")]
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes;
        if (scenes == null || scenes.Length == 0)
            throw new System.Exception("No scenes are enabled in Build Settings.");

        foreach (var scene in scenes)
        {
            if (scene.enabled && !File.Exists(scene.path))
                throw new System.Exception("Scene not found: " + scene.path);
        }

        Directory.CreateDirectory("Build/Android");
        var options = new BuildPlayerOptions
        {
            scenes = System.Array.FindAll(scenes, s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = "Build/Android/ColorArena3D.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result);
        
        Debug.Log("APK created: " + options.locationPathName);
    }
}
