using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WordIsland.EditorTools
{
    /// <summary>Command-line and menu builds. Used for the verification loop.</summary>
    public static class BuildTool
    {
        [MenuItem("Word Island/Build Windows")]
        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/WordIsland.exe");
        }

        [MenuItem("Word Island/Build WebGL")]
        public static void BuildWebGL()
        {
            Build(BuildTarget.WebGL, "Builds/WebGL");
        }

        static void Build(BuildTarget target, string location)
        {
            var scenes = new System.Collections.Generic.List<string>();
            foreach (var s in EditorBuildSettings.scenes)
                if (s.enabled) scenes.Add(s.path);
            if (scenes.Count == 0) scenes.Add("Assets/_Project/Scenes/Main.unity");

            string dir = target == BuildTarget.WebGL ? location : Path.GetDirectoryName(location);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var options = new BuildPlayerOptions
            {
                scenes = scenes.ToArray(),
                locationPathName = location,
                target = target,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"[WordIsland] Build {summary.result} | {summary.totalSize / (1024f * 1024f):F2} MB | {summary.totalErrors} errors | {summary.totalTime}");

            if (Application.isBatchMode)
                EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
