using ARShooter.App;
using ARShooter.Audio;
using ARShooter.Controls;
using ARShooter.Effects;
using ARShooter.Player;
using ARShooter.Scanning;
using ARShooter.Session;
using ARShooter.Shots;
using ARShooter.Targets;
using ARShooter.UI;
using ARShooter.View;
using ARShooter.Weapons;
using ARShooter.World;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// ARShooter > Build > Solo Scene: makes Assets/Scenes/Solo.unity from scratch, fully wired.
    /// AR Session + XR Origin (with raycast, plane and point cloud managers), a light, the Gun Rig under the AR camera with
    /// every gun model, the Player (gun, touch trigger, tilt reload, shot resolver, health, audio), the practice
    /// target, the shared effects, the HUD, the menu screens and the app with the solo session. It overwrites the scene file, so make changes in prefabs and tuning assets.
    /// </summary>
    public static class SoloSceneBuilder
    {
        /// <summary>
        /// The gun is drawn this much smaller and nearer, which looks the same but keeps it in front of any real
        /// thing, so a sofa you lean on does not cut through it.
        /// </summary>
        private const float GunViewScale = 0.35f;

        [MenuItem("ARShooter/Build/Solo Scene")]
        public static void Build()
        {
            WeaponAssetsBuilder.Build();
            CombatAssetsBuilder.Build();
            LoadOrCreatePanelSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // Open the new scene BEFORE loading the assets: opening a scene unloads assets nothing uses yet, and
            // links made to an unloaded asset are saved as empty.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var loadout = AssetDatabase.LoadAssetAtPath<WeaponLoadout>(ProjectPaths.Loadout);
            var profile = AssetDatabase.LoadAssetAtPath<ViewModelProfile>(ProjectPaths.ViewModelProfile);
            var fxMaterial = AssetDatabase.LoadAssetAtPath<Material>(ProjectPaths.FxGlowMaterial);
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(ProjectPaths.PanelSettings);
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ProjectPaths.HudUxml);
            var menuUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ProjectPaths.MenuUxml);
            var tiltTuning = AssetDatabase.LoadAssetAtPath<TiltReloadTuning>(ProjectPaths.TiltReloadTuning);
            var playerTuning = AssetDatabase.LoadAssetAtPath<PlayerTuning>(ProjectPaths.PlayerTuning);
            var targetPrefab = AssetDatabase.LoadAssetAtPath<PracticeTarget>(ProjectPaths.TargetPrefab);
            var scanTuning = AssetDatabase.LoadAssetAtPath<ScanTuning>(ProjectPaths.ScanTuning);
            var coverPlane = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectPaths.CoverPlanePrefab);
            if (loadout == null || profile == null || fxMaterial == null || panel == null || uxml == null
                || menuUxml == null || tiltTuning == null || playerTuning == null || targetPrefab == null || coverPlane == null
                || scanTuning == null)
            {
                Debug.LogError("[SoloSceneBuilder] Missing assets; check the errors above.");
                return;
            }

            // --- AR core objects, made with AR Foundation's own menu items so they match the package version.
            if (!EditorApplication.ExecuteMenuItem("GameObject/XR/AR Session") ||
                !EditorApplication.ExecuteMenuItem("GameObject/XR/XR Origin (Mobile AR)"))
            {
                Debug.LogError("[SoloSceneBuilder] AR Foundation's GameObject > XR menu items were not found.");
                return;
            }

            var origin = Object.FindFirstObjectByType<XROrigin>();
            Camera arCamera = origin.Camera;
            arCamera.nearClipPlane = 0.03f;   // the held gun is drawn a few cm from the lens
            arCamera.farClipPlane = 60f;
            var raycastManager = origin.gameObject.AddComponent<ARRaycastManager>();
            var planeManager = origin.gameObject.AddComponent<ARPlaneManager>();
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;

            planeManager.planePrefab = coverPlane;
            var landmarks = origin.gameObject.AddComponent<ARPointCloudManager>();

            // Real things in front of game objects hide them, on phones that can measure depth.
            var occlusion = arCamera.gameObject.AddComponent<AROcclusionManager>();
            occlusion.requestedEnvironmentDepthMode = EnvironmentDepthMode.Best;
            occlusion.requestedOcclusionPreferenceMode = OcclusionPreferenceMode.PreferEnvironmentOcclusion;

            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.None;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // --- Player: gun logic, trigger, hit test, sound.
            var player = new GameObject("Player");
            var gun = player.AddComponent<GunController>();
            var trigger = player.AddComponent<TouchTriggerInput>();
            var resolver = player.AddComponent<ArShotResolver>();
            var audioSource = player.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            var tilt = player.AddComponent<TiltReloadInput>();
            var health = player.AddComponent<PlayerHealth>();
            var gunAudio = player.AddComponent<GunAudio>();

            // --- Gun Rig: child of the AR camera, holds every gun model.
            var rig = new GameObject("Gun Rig");
            var view = new GameObject("Gun View").transform;
            view.SetParent(arCamera.transform, false);
            view.localScale = Vector3.one * GunViewScale;
            rig.transform.SetParent(view, false);
            rig.transform.localPosition = profile.RestPosition;
            var viewModel = rig.AddComponent<GunViewModel>();
            var models = new Object[loadout.Count];
            for (int i = 0; i < loadout.Count; i++)
            {
                models[i] = InstantiateModelFor(loadout.Get(i), rig.transform);
            }

            // --- Shared shot effects.
            var effectsRoot = new GameObject("Shot Effects");
            ParticleSystem flash = MakeFx(effectsRoot, "Muzzle Flash", fxMaterial, 16, ParticleSystemRenderMode.Billboard,
                0.06f, new Color(0.62f, 0.9f, 1f), 0f, 0f, true);
            ParticleSystem tracer = MakeFx(effectsRoot, "Tracer", fxMaterial, 64, ParticleSystemRenderMode.Stretch,
                0.03f, new Color(0.6f, 0.9f, 1f), 0f, 0.012f, false);
            ParticleSystem impact = MakeFx(effectsRoot, "Impact Sparks", fxMaterial, 256, ParticleSystemRenderMode.Stretch,
                0.007f, new Color(0.5f, 0.86f, 1f), 1f, 0.02f, true);
            var effects = effectsRoot.AddComponent<ShotEffects>();

            // --- Practice target and its sparks.
            var target = (PracticeTarget)PrefabUtility.InstantiatePrefab(targetPrefab);
            var targetEffectsRoot = new GameObject("Target Effects");
            ParticleSystem targetSparks = MakeFx(targetEffectsRoot, "Target Sparks", fxMaterial, 256,
                ParticleSystemRenderMode.Stretch, 0.011f, new Color(1f, 0.48f, 0.18f), 0.6f, 0.02f, true);
            var targetEffects = targetEffectsRoot.AddComponent<TargetEffects>();

            // --- Dots on what the phone is following, during the scan.
            ParticleSystem dotSystem = MakeFx(new GameObject("Scan Effects"), "Landmark Dots", fxMaterial, 512,
                ParticleSystemRenderMode.Billboard, 0.02f, Color.white, 0f, 0f, false);
            var dots = dotSystem.gameObject.AddComponent<LandmarkDots>();

            // --- HUD.
            var hudObject = new GameObject("HUD");
            hudObject.SetActive(false);
            var document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = uxml;
            var hud = hudObject.AddComponent<HudView>();
            hudObject.SetActive(true);

            var menuObject = new GameObject("Menu");
            menuObject.SetActive(false);
            var menuDocument = menuObject.AddComponent<UIDocument>();
            menuDocument.panelSettings = panel;
            menuDocument.visualTreeAsset = menuUxml;
            menuDocument.sortingOrder = 1;
            var menu = menuObject.AddComponent<SoloMenuView>();
            var guide = menuObject.AddComponent<ScanGuideView>();
            menuObject.SetActive(true);

            var app = new GameObject("App");
            app.AddComponent<AppBootstrap>();
            var scanner = app.AddComponent<RoomScanner>();
            var session = app.AddComponent<SoloSession>();
            var coverGrid = app.AddComponent<CoverGrid>();

            // --- Wiring.
            EditorUtil.Set(gun, "_loadout", loadout);
            EditorUtil.Set(gun, "_aimCamera", arCamera);
            EditorUtil.Set(gun, "_trigger", trigger);
            EditorUtil.Set(gun, "_shotResolver", resolver);
            EditorUtil.Set(gun, "_muzzleSource", viewModel);
            EditorUtil.Set(trigger, "_pointerBlocker", hud);
            EditorUtil.Set(resolver, "_raycastManager", raycastManager);
            EditorUtil.Set(gunAudio, "_gun", gun);
            EditorUtil.Set(viewModel, "_profile", profile);
            EditorUtil.Set(viewModel, "_gun", gun);
            EditorUtil.SetArray(viewModel, "_models", models);
            EditorUtil.Set(effects, "_gun", gun);
            EditorUtil.Set(effects, "_muzzleFlash", flash);
            EditorUtil.Set(effects, "_tracer", tracer);
            EditorUtil.Set(effects, "_impact", impact);
            EditorUtil.Set(hud, "_gun", gun);
            EditorUtil.Set(hud, "_aimCamera", arCamera);
            EditorUtil.Set(hud, "_readoutAnchor", viewModel);
            EditorUtil.Set(hud, "_health", health);
            EditorUtil.Set(hud, "_session", session);
            EditorUtil.Set(gun, "_tiltReload", tilt);
            EditorUtil.Set(tilt, "_phone", arCamera.transform);
            EditorUtil.Set(tilt, "_tuning", tiltTuning);
            EditorUtil.Set(resolver, "_arCamera", arCamera);
            EditorUtil.Set(health, "_phone", arCamera.transform);
            EditorUtil.Set(health, "_tuning", playerTuning);
            EditorUtil.Set(target, "_player", health);
            EditorUtil.Set(target, "_room", resolver);
            EditorUtil.Set(target, "_phone", arCamera.transform);
            EditorUtil.Set(targetEffects, "_target", target);
            EditorUtil.Set(targetEffects, "_sparks", targetSparks);
            EditorUtil.Set(session, "_gun", gun);
            EditorUtil.Set(session, "_gunRig", rig);
            EditorUtil.Set(session, "_target", target);
            EditorUtil.Set(session, "_health", health);
            EditorUtil.Set(session, "_scan", scanner);
            EditorUtil.Set(scanner, "_tuning", scanTuning);
            EditorUtil.Set(scanner, "_phone", arCamera.transform);
            EditorUtil.Set(scanner, "_planes", planeManager);
            EditorUtil.Set(scanner, "_landmarks", landmarks);
            EditorUtil.Set(dots, "_scan", scanner);
            EditorUtil.Set(dots, "_landmarks", landmarks);
            EditorUtil.Set(dots, "_phone", arCamera.transform);
            EditorUtil.Set(guide, "_scan", scanner);
            EditorUtil.Set(guide, "_session", session);
            EditorUtil.Set(coverGrid, "_session", session);
            EditorUtil.Set(coverGrid, "_target", target);
            EditorUtil.Set(menu, "_session", session);
            EditorUtil.Set(menu, "_loadout", loadout);

            ProjectPaths.EnsureFolderFor(ProjectPaths.SoloScene);
            EditorSceneManager.SaveScene(scene, ProjectPaths.SoloScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ProjectPaths.SoloScene, true) };
            AssetDatabase.SaveAssets();

            int empty = SceneReferenceCheck.ReportEmptyReferences(EditorSceneManager.OpenScene(ProjectPaths.SoloScene));
            if (empty > 0)
            {
                Debug.LogError($"[SoloSceneBuilder] {ProjectPaths.SoloScene} saved with {empty} empty link(s); see the errors above.");
                return;
            }

            Debug.Log($"[SoloSceneBuilder] Built {ProjectPaths.SoloScene} and set it as the only scene in the build.");
        }

        private static Object InstantiateModelFor(WeaponDefinition weapon, Transform parent)
        {
            foreach (string path in new[] { ProjectPaths.RiflePrefab, ProjectPaths.PistolPrefab })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GunModel>(path);
                if (prefab == null || prefab.Weapon != weapon) continue;
                var instance = (GunModel)PrefabUtility.InstantiatePrefab(prefab, parent);
                instance.gameObject.SetActive(false);
                return instance;
            }

            Debug.LogError($"[SoloSceneBuilder] No gun model prefab for weapon '{weapon.name}'.");
            return null;
        }

        /// <summary>
        /// A world-space particle system that only shows what code emits: it plays and loops but its own
        /// emission is off. No shadows. Colour can fade over each particle's life.
        /// </summary>
        private static ParticleSystem MakeFx(GameObject parent, string name, Material material, int maxParticles,
            ParticleSystemRenderMode mode, float size, Color color, float gravity, float velocityScale, bool fadeOut)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.duration = 1f;
            main.loop = true;
            main.playOnAwake = true;
            main.startSpeed = 0f;
            main.startLifetime = 0.2f;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.maxParticles = maxParticles;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            if (fadeOut)
            {
                ParticleSystem.ColorOverLifetimeModule fade = ps.colorOverLifetime;
                fade.enabled = true;
                var gradient = new Gradient();
                gradient.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
                fade.color = gradient;
            }

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = mode;
            renderer.velocityScale = velocityScale;
            renderer.lengthScale = mode == ParticleSystemRenderMode.Stretch ? 1f : 0f;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return ps;
        }

        private static PanelSettings LoadOrCreatePanelSettings()
        {
            var existing = AssetDatabase.LoadAssetAtPath<PanelSettings>(ProjectPaths.PanelSettings);
            if (existing != null) return existing;

            var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ProjectPaths.Theme);
            if (theme == null)
            {
                Debug.LogError($"[SoloSceneBuilder] Theme missing at {ProjectPaths.Theme}.");
                return null;
            }

            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = theme;
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 1f;   // landscape phones vary in width; match height so text keeps its size
            AssetDatabase.CreateAsset(panel, ProjectPaths.PanelSettings);
            return panel;
        }
    }
}
