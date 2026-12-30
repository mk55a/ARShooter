using ARShooter.Controls;
using ARShooter.Player;
using ARShooter.Scanning;
using ARShooter.Targets;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// Builds what the solo fight needs besides guns: the practice target prefab, the grid shown on found
    /// surfaces, and the tuning assets. Existing assets are kept, so your changes survive running it again.
    /// </summary>
    public static class CombatAssetsBuilder
    {
        private static readonly Color Orange = new Color(1f, 0.48f, 0.18f);

        [MenuItem("ARShooter/Build/Target and Cover")]
        public static void Build()
        {
            EditorUtil.LoadOrCreate<TiltReloadTuning>(ProjectPaths.TiltReloadTuning);
            EditorUtil.LoadOrCreate<PlayerTuning>(ProjectPaths.PlayerTuning);
            EditorUtil.LoadOrCreate<ScanTuning>(ProjectPaths.ScanTuning);
            ModelSetup.SetUpPictures();
            var tuning = EditorUtil.LoadOrCreate<TargetTuning>(ProjectPaths.TargetTuning);
            if (AssetDatabase.LoadAssetAtPath<GameObject>(ProjectPaths.TargetPrefab) == null) BuildTarget(tuning);
            LinkHitFeel();
            if (AssetDatabase.LoadAssetAtPath<GameObject>(ProjectPaths.CoverPlanePrefab) == null) BuildCoverPlane();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Makes the hit feel asset, and gives it to a target prefab that does not have one yet.</summary>
        private static void LinkHitFeel()
        {
            var feel = EditorUtil.LoadOrCreate<HitFeelTuning>(ProjectPaths.HitFeel);
            EditorUtil.SetIfEmpty(feel, "_hitClip", EditorUtil.LoadSound("Target_Hit"));
            EditorUtil.SetIfEmpty(feel, "_breakClip", EditorUtil.LoadSound("Target_Break"));
            EditorUtil.SetIfEmpty(feel, "_targetFireClip", EditorUtil.LoadSound("Target_Fire"));
            var target = AssetDatabase.LoadAssetAtPath<PracticeTarget>(ProjectPaths.TargetPrefab);
            if (target != null) EditorUtil.SetIfEmpty(target, "_feel", feel);
        }

        private static void BuildTarget(TargetTuning tuning)
        {
            GameObject source = ModelSetup.SetUpModel(ProjectPaths.TargetMesh);
            if (source == null) return;

            var root = new GameObject("PracticeTarget");
            var body = new GameObject("Body");
            body.transform.SetParent(root.transform, false);
            var collider = body.AddComponent<SphereCollider>();
            collider.radius = 0.25f;
            collider.isTrigger = true;
            var model = (GameObject)PrefabUtility.InstantiatePrefab(source, body.transform);
            model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);   // its front has to face the player
            ModelSetup.NoShadows(model);
            body.SetActive(false);

            EnemyBolt bolt = BuildBolt(root.transform);

            var target = root.AddComponent<PracticeTarget>();
            EditorUtil.Set(target, "_tuning", tuning);
            EditorUtil.Set(target, "_body", body.transform);
            EditorUtil.Set(target, "_ring", model.transform.Find("Ring"));
            EditorUtil.Set(target, "_bolt", bolt);
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            EditorUtil.SetArray(target, "_glowing", System.Array.ConvertAll(renderers, r => (Object)r));
            Save(root, ProjectPaths.TargetPrefab);
        }

        private static EnemyBolt BuildBolt(Transform parent)
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Bolt";
            Object.DestroyImmediate(ball.GetComponent<Collider>());   // it must not stop the player's own shots
            ball.transform.SetParent(parent, false);
            ball.transform.localScale = Vector3.one * 0.07f;
            ball.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(ProjectPaths.TargetGlowMaterial);
            var trail = ball.AddComponent<TrailRenderer>();
            trail.time = 0.16f;
            trail.startWidth = 0.06f;
            trail.endWidth = 0f;
            trail.startColor = Orange;
            trail.endColor = new Color(Orange.r, Orange.g, Orange.b, 0f);
            Material trailMaterial = ModelSetup.LoadOrCreateShaderMaterial(ProjectPaths.FxTrailMaterial, ProjectPaths.FxGlowShader);
            trailMaterial.SetFloat("_Trail", 1f);
            trail.sharedMaterial = trailMaterial;
            var bolt = ball.AddComponent<EnemyBolt>();
            EditorUtil.Set(bolt, "_trail", trail);
            ModelSetup.NoShadows(ball);
            ball.SetActive(false);
            return bolt;
        }

        private static void BuildCoverPlane()
        {
            var root = new GameObject("CoverPlane");
            root.AddComponent<ARPlane>();
            root.AddComponent<MeshFilter>();
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial =
                ModelSetup.LoadOrCreateShaderMaterial(ProjectPaths.CoverGridMaterial, ProjectPaths.CoverGridShader);
            root.AddComponent<ARPlaneMeshVisualizer>();
            ModelSetup.NoShadows(root);
            Save(root, ProjectPaths.CoverPlanePrefab);
        }

        private static void Save(GameObject root, string path)
        {
            ProjectPaths.EnsureFolderFor(path);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }
}
