using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class Stage2WebGLBuilder
{
    public static void Build()
    {
        var args = Environment.GetCommandLineArgs();
        int outputIndex = Array.IndexOf(args, "-buildOutput");
        if (outputIndex < 0 || outputIndex + 1 >= args.Length)
            throw new ArgumentException("Missing -buildOutput path");
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = args[outputIndex + 1],
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("WebGL build failed: " + report.summary.result);
    }
}
