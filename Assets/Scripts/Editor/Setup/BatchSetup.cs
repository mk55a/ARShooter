using ARShooter.EditorTools.Build;
using UnityEditor;
using UnityEngine;

namespace ARShooter.EditorTools.Setup
{
    /// <summary>
    /// Runs every setup step in order. Menu: ARShooter > Setup > Run All. Headless:
    /// <c>-executeMethod ARShooter.EditorTools.Setup.BatchSetup.RunAll</c> (quits with code 1 on any error).
    /// </summary>
    public static class BatchSetup
    {
        [MenuItem("ARShooter/Setup/Run All (configure + build scene)")]
        public static void RunAllFromMenu() => Run();

        public static void RunAll()
        {
            bool failed = false;
            void OnLog(string message, string stack, LogType type)
            {
                if (type == LogType.Error || type == LogType.Exception) failed = true;
            }

            Application.logMessageReceived += OnLog;
            try
            {
                Run();
            }
            finally
            {
                Application.logMessageReceived -= OnLog;
            }

            if (Application.isBatchMode) EditorApplication.Exit(failed ? 1 : 0);
        }

        private static void Run()
        {
            ProjectConfigurator.Configure();
            SoloSceneBuilder.Build();
            AssetDatabase.SaveAssets();
        }
    }
}
