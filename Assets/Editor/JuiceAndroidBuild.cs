using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class JuiceAndroidBuild
{
    [MenuItem("Mini-Knight/Build Android APK")]
    public static void BuildApk()
    {
        Build("Mini-Knight.apk", BuildOptions.None);
    }

    [MenuItem("Mini-Knight/Build Android APK with Profiler")]
    public static void BuildProfilerApk()
    {
        Build("Mini-Knight-Profiler.apk", BuildOptions.Development | BuildOptions.ConnectWithProfiler);
    }

    private static void Build(string fileName, BuildOptions options)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new BuildFailedException("Install Android Build Support, Android SDK & NDK Tools and OpenJDK for this editor in Unity Hub.");

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Switch the active Build Profile to Android before building.");

        string directory = Path.GetFullPath("Builds/Android");
        Directory.CreateDirectory(directory);
        string output = Path.Combine(directory, fileName);

        var buildSettings = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = output,
            target = BuildTarget.Android,
            options = options
        };

        bool originalAppBundle = EditorUserBuildSettings.buildAppBundle;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport report = BuildPipeline.BuildPlayer(buildSettings);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build ended with {report.summary.result}.");

            Debug.Log($"APK saved to {output}");
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = originalAppBundle;
        }
    }
}
