using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// ARShooter > Build > Android APK: builds every enabled scene into Builds/ARShooter.apk. Use it to check a
    /// build headless or to share an APK; for day-to-day testing on a phone use File > Build And Run.
    /// Headless: <c>-executeMethod ARShooter.EditorTools.Build.AndroidBuilder.BuildApk</c>.
    /// </summary>
    public static class AndroidBuilder
    {
        public const string OutputPath = "Builds/ARShooter.apk";

        [MenuItem("ARShooter/Build/Android APK")]
        public static void BuildApk()
        {
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            bool ok = summary.result == BuildResult.Succeeded;
            string message = $"[AndroidBuilder] {summary.result}: {OutputPath}, {summary.totalSize / (1024f * 1024f):0.0} MB, " +
                             $"{summary.totalTime.TotalMinutes:0.0} min, {summary.totalErrors} error(s).";
            if (ok) Debug.Log(message);
            else Debug.LogError(message);

            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
