using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace ARShooter.EditorTools.Setup
{
    /// <summary>
    /// Installs the packages the AR shooter needs through the Package Manager API, so the
    /// manifest is never edited by hand. No versions are given: Unity picks the newest version
    /// that is verified for this Editor. Run it from the menu, or headless with
    /// <c>-executeMethod ARShooter.EditorTools.Setup.PackageInstaller.InstallBatch</c>.
    /// </summary>
    public static class PackageInstaller
    {
        private static readonly string[] Packages =
        {
            "com.unity.xr.arfoundation",       // AR Foundation: cross-platform AR (camera feed, tracking, planes, images).
            "com.unity.xr.arcore",             // Google ARCore XR Plugin: the Android backend for AR Foundation.
            "com.unity.xr.management",         // XR Plug-in Management: turns the ARCore loader on for Android.
            "com.unity.netcode.gameobjects",   // Netcode for GameObjects: host/join, synced objects, RPCs.
            "com.unity.transport",             // Unity Transport: the network layer Netcode sends over (UDP on local Wi-Fi).
        };

        private static AddAndRemoveRequest _request;

        [MenuItem("ARShooter/Setup/Install Packages")]
        public static void Install()
        {
            Debug.Log("[PackageInstaller] Adding: " + string.Join(", ", Packages));
            _request = Client.AddAndRemove(Packages, null);
            EditorApplication.update += Poll;
        }

        /// <summary>Entry point for batch mode; quits the Editor when the request finishes.</summary>
        public static void InstallBatch() => Install();

        private static void Poll()
        {
            if (_request == null || !_request.IsCompleted)
            {
                return;
            }

            EditorApplication.update -= Poll;
            bool ok = _request.Status == StatusCode.Success;
            if (ok)
            {
                foreach (var info in _request.Result)
                {
                    Debug.Log($"[PackageInstaller] {info.name} {info.version}");
                }
            }
            else
            {
                Debug.LogError("[PackageInstaller] Failed: " + _request.Error?.message);
            }

            _request = null;
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }
    }
}
