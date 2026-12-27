using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

namespace ARShooter.EditorTools.Setup
{
    /// <summary>
    /// One click (ARShooter > Setup > Configure Android + ARCore) sets every project setting the phone build
    /// needs: landscape only, IL2CPP + ARM64, minimum Android 10 (API 29), OpenGL ES 3, the ARCore loader on for
    /// Android (marked Required), and the AR camera background feature on every URP renderer. Safe to run again.
    /// </summary>
    public static class ProjectConfigurator
    {
        private const string ProductName = "AR Shooter";
        private const string ApplicationId = "com.mk55a.arshooter";
        private const string ARCoreLoaderType = "UnityEngine.XR.ARCore.ARCoreLoader";
        private const string SimulationLoaderType = "UnityEngine.XR.Simulation.SimulationLoader";

        [MenuItem("ARShooter/Setup/Configure Android + ARCore")]
        public static void Configure()
        {
            ConfigurePlayer();
            bool xr = ConfigureXR();
            ConfigureARCore();
            int features = AddBackgroundFeatureToRenderers();
            AssetDatabase.SaveAssets();
            Debug.Log($"[ProjectConfigurator] Done. ARCore loader {(xr ? "on" : "NOT set (see errors)")}, " +
                      $"AR background feature added to {features} renderer(s).");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel29)
            {
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            }

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        }

        /// <summary>
        /// ARShooter > Setup > Enable XR Simulation (Play Mode on PC): turns on AR Foundation's XR Simulation for the
        /// Windows (Standalone) tab, so pressing Play shows a simulated room with planes instead of a black screen.
        /// It only affects the Editor and PC builds; the phone build keeps using ARCore.
        /// </summary>
        [MenuItem("ARShooter/Setup/Enable XR Simulation (Play Mode on PC)")]
        public static void EnableSimulation()
        {
            bool ok = EnableLoader(BuildTargetGroup.Standalone, SimulationLoaderType,
                "Windows, Mac, Linux tab > tick XR Simulation");
            AssetDatabase.SaveAssets();
            Debug.Log(ok
                ? "[ProjectConfigurator] XR Simulation is on for Play Mode. Press Play; hold right mouse + WASD to move."
                : "[ProjectConfigurator] XR Simulation NOT turned on (see the error above).");
        }

        private static bool ConfigureXR() =>
            EnableLoader(BuildTargetGroup.Android, ARCoreLoaderType, "Android tab > tick Google ARCore");

        /// <summary>Turns on one XR loader for one platform tab of XR Plug-in Management. Safe to run again.</summary>
        private static bool EnableLoader(BuildTargetGroup group, string loaderType, string manualStep)
        {
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.settingsKey,
                out XRGeneralSettingsPerBuildTarget perTarget);
            if (perTarget == null)
            {
                ProjectPaths.EnsureFolder(ProjectPaths.XRSettingsFolder.Replace("/Settings", ""));
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey, perTarget, true);
            }

            if (!perTarget.HasManagerSettingsForBuildTarget(group))
            {
                perTarget.CreateDefaultManagerSettingsForBuildTarget(group);
            }

            XRGeneralSettings settings = perTarget.SettingsForBuildTarget(group);
            settings.InitManagerOnStart = true;
            XRManagerSettings manager = settings.Manager;
            bool hasLoader = manager.activeLoaders.Any(l => l != null && l.GetType().FullName == loaderType);
            bool ok = hasLoader || XRPackageMetadataStore.AssignLoader(manager, loaderType, group);
            if (!ok)
            {
                Debug.LogError($"[ProjectConfigurator] Could not turn on {loaderType}. Do it by hand: Edit > Project " +
                               $"Settings > XR Plug-in Management > {manualStep}.");
            }

            EditorUtility.SetDirty(perTarget);
            EditorUtility.SetDirty(settings);
            EditorUtility.SetDirty(manager);
            return ok;
        }

        private static void ConfigureARCore()
        {
            ARCoreSettings settings = ARCoreSettings.currentSettings;
            if (settings == null)
            {
                settings = AssetDatabase.LoadAssetAtPath<ARCoreSettings>(ProjectPaths.ARCoreSettings);
                if (settings == null)
                {
                    ProjectPaths.EnsureFolder(ProjectPaths.XRSettingsFolder);
                    settings = ScriptableObject.CreateInstance<ARCoreSettings>();
                    AssetDatabase.CreateAsset(settings, ProjectPaths.ARCoreSettings);
                }

                ARCoreSettings.currentSettings = settings;
            }

            settings.requirement = ARCoreSettings.Requirement.Required;
            settings.depth = ARCoreSettings.Requirement.Optional;
            EditorUtility.SetDirty(settings);
        }

        /// <summary>Adds ARBackgroundRendererFeature (draws the camera feed) to each URP renderer that lacks it.</summary>
        private static int AddBackgroundFeatureToRenderers()
        {
            int added = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:UniversalRendererData", new[] { ProjectPaths.RendererSettingsFolder }))
            {
                var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(AssetDatabase.GUIDToAssetPath(guid));
                if (data == null || data.rendererFeatures.Any(f => f is ARBackgroundRendererFeature)) continue;

                var feature = ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();
                feature.name = nameof(ARBackgroundRendererFeature);
                AssetDatabase.AddObjectToAsset(feature, data);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long localId);

                // Same steps as URP's own "Add Renderer Feature" button: the list and its id map must match.
                var so = new SerializedObject(data);
                SerializedProperty features = so.FindProperty("m_RendererFeatures");
                SerializedProperty map = so.FindProperty("m_RendererFeatureMap");
                features.arraySize++;
                features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = feature;
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(data);
                added++;
            }

            return added;
        }
    }
}
