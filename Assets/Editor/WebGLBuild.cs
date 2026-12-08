using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Editor-only tool: Release WebGL build of the enabled scenes and a short report for TDD section 7
// (build size, build time, result). Run it in a separate checkout so the main project keeps its platform:
//   Unity -batchmode -projectPath <copy> -buildTarget WebGL -executeMethod WebGLBuild.Run -quit -logFile <log>
//         [-webglOutput <folder>] [-webglReport <file>]
public static class WebGLBuild
{
    public static void Run()
    {
        string output = GetArg("-webglOutput") ?? "Builds/WebGL";
        string reportPath = GetArg("-webglReport") ?? Path.Combine(output, "build-report.txt");
        string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });

        BuildSummary summary = report.summary;
        string text = $"result {summary.result}\n" +
            $"time {summary.totalTime.TotalSeconds:0} s\n" +
            $"size {summary.totalSize / (1024f * 1024f):0.0} MB (sum of output files)\n" +
            $"errors {summary.totalErrors}, warnings {summary.totalWarnings}\n" +
            $"compression {PlayerSettings.WebGL.compressionFormat}\n";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath)));
        File.WriteAllText(reportPath, text);
        Debug.Log("[WebGLBuild]\n" + text);
        EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}
