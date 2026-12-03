using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class Week16Build
{
    private static readonly string[] Scenes = { "Assets/Scenes/StartScene.unity", "Assets/Scenes/GameScene.unity" };

    public static void Windows()
    {
        Build("build/week16-windows/Sipa Challenge 3D.exe", BuildTarget.StandaloneWindows64,
            BuildOptions.Development | BuildOptions.CleanBuildCache);
    }

    public static void Android()
    {
        // Use the project's Android settings and a local test build, not a Play Store release.
        EditorUserBuildSettings.buildAppBundle = false;
        Build("Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_16/Fernandez_Clifford_John_AS3.apk",
            BuildTarget.Android, BuildOptions.None);
    }

    private static void Build(string path, BuildTarget target, BuildOptions options)
    {
        // Select the target at editor startup so URP strips resources for the correct platform.
        if (EditorUserBuildSettings.activeBuildTarget != target)
            throw new InvalidOperationException("Start Unity with -buildTarget " +
                (target == BuildTarget.Android ? "Android" : "Win64") + " before this build method.");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = Scenes, locationPathName = path, target = target, options = options,
            extraScriptingDefines = target == BuildTarget.StandaloneWindows64 ? new[] { "SIPA_EVIDENCE" } : new string[0]
        });
        Directory.CreateDirectory(".utmp/week16-build");
        File.WriteAllText(".utmp/week16-build/" + target + ".txt",
            "Result: " + report.summary.result + "\nErrors: " + report.summary.totalErrors +
            "\nWarnings: " + report.summary.totalWarnings + "\nSize: " + report.summary.totalSize +
            "\nDuration: " + report.summary.totalTime);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Week 16 build failed: " + report.summary.result);
    }
}
