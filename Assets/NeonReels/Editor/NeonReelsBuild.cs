using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NeonReels.EditorTools
{
    /// <summary>Batch-mode build entry points (also used by CI).
    /// Example: Unity -batchmode -nographics -quit -projectPath . -executeMethod NeonReels.EditorTools.NeonReelsBuild.BuildWebGL</summary>
    public static class NeonReelsBuild
    {
        [MenuItem("Neon Reels/Build/WebGL")] public static void BuildWebGL() { Build(BuildTarget.WebGL, "Builds/WebGL"); }
        [MenuItem("Neon Reels/Build/Windows 64")] public static void BuildWindows64() { Build(BuildTarget.StandaloneWindows64, "Builds/Windows/NeonReels.exe"); }
        [MenuItem("Neon Reels/Build/Linux 64")] public static void BuildLinux64() { Build(BuildTarget.StandaloneLinux64, "Builds/Linux/NeonReels.x86_64"); }
        [MenuItem("Neon Reels/Build/macOS")] public static void BuildMac() { Build(BuildTarget.StandaloneOSX, "Builds/macOS/NeonReels.app"); }

        private static string CommandLineArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }

        private static void Build(BuildTarget target, string output)
        {
            // GameCI passes the output folder as "-customBuildPath <dir>" (a directory for every platform).
            string custom = CommandLineArg("-customBuildPath");
            if (!string.IsNullOrEmpty(custom))
                output = target == BuildTarget.WebGL ? custom : Path.Combine(custom, Path.GetFileName(output));

            NeonReelsSceneBuilder.BuildScene();

            PlayerSettings.companyName = "NeonReels";
            PlayerSettings.productName = "Neon Reels";
            PlayerSettings.runInBackground = true;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            if (target == BuildTarget.WebGL)
            {
                // Uncompressed output works on any static host (python -m http.server, GitHub Pages).
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            }

            string dir = target == BuildTarget.WebGL ? output : Path.GetDirectoryName(output);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { NeonReelsSceneBuilder.ScenePath },
                locationPathName = output,
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log("NeonReels build " + summary.result + ": " + summary.outputPath + " (" + summary.totalSize + " bytes, " + summary.totalErrors + " errors)");
            if (summary.result != BuildResult.Succeeded)
                throw new Exception("NeonReels build failed: " + summary.result);
        }
    }
}
