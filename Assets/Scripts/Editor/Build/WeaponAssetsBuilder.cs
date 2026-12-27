using ARShooter.Core.Weapons;
using ARShooter.View;
using ARShooter.Weapons;
using UnityEditor;
using UnityEngine;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// Builds the starter guns: import settings and materials for the gun models (Art/Models, made in Blender by
    /// Tools/Models), one prefab per gun, their WeaponDefinition tuning assets, the Loadout and the
    /// ViewModelProfile. Existing assets are kept, so your tuning survives running it again; only the first
    /// version's box guns are replaced.
    /// </summary>
    public static class WeaponAssetsBuilder
    {
        [MenuItem("ARShooter/Build/Weapons and Gun Models")]
        public static void Build()
        {
            ModelSetup.LoadOrCreateShaderMaterial(ProjectPaths.FxGlowMaterial, ProjectPaths.FxGlowShader);
            ModelSetup.SetUpPictures();

            WeaponDefinition rifle = LoadOrCreateWeapon(ProjectPaths.RifleWeapon, so =>
            {
                Str(so, "_displayName", "RIFLE");
                Enum(so, "_fireMode", (int)FireMode.Automatic);
                Num(so, "_roundsPerMinute", 600f);
                Int(so, "_magazineSize", 30);
                Num(so, "_reloadSeconds", 1.8f);
                Num(so, "_damage", 10f);
                Num(so, "_baseSpreadDegrees", 0.4f);
                Num(so, "_bloomPerShotDegrees", 0.25f);
                Num(so, "_maxBloomDegrees", 3f);
                Num(so, "_recoilImpulse", 0.3f);
                Num(so, "_recoilKickBack", 0.03f);
                Num(so, "_recoilClimbDegrees", 4f);
                Num(so, "_muzzleFlashSize", 0.07f);
            });

            WeaponDefinition pistol = LoadOrCreateWeapon(ProjectPaths.PistolWeapon, so =>
            {
                Str(so, "_displayName", "PISTOL");
                Enum(so, "_fireMode", (int)FireMode.SemiAutomatic);
                Num(so, "_roundsPerMinute", 400f);
                Int(so, "_magazineSize", 12);
                Num(so, "_reloadSeconds", 1.2f);
                Num(so, "_damage", 20f);
                Num(so, "_baseSpreadDegrees", 0.2f);
                Num(so, "_bloomPerShotDegrees", 0.6f);
                Num(so, "_maxBloomDegrees", 2.5f);
                Num(so, "_recoilImpulse", 0.6f);
                Num(so, "_recoilRecoveryRate", 10f);
                Num(so, "_recoilKickBack", 0.025f);
                Num(so, "_recoilClimbDegrees", 8f);
                Num(so, "_muzzleFlashSize", 0.05f);
                Int(so, "_impactSparks", 8);
            });

            var loadout = EditorUtil.LoadOrCreate<WeaponLoadout>(ProjectPaths.Loadout);
            if (loadout.Count == 0)
            {
                EditorUtil.SetArray(loadout, "_weapons", new Object[] { rifle, pistol });
            }

            EditorUtil.LoadOrCreate<ViewModelProfile>(ProjectPaths.ViewModelProfile);

            Describe(rifle, "Hold to keep firing", ProjectPaths.RiflePicture);
            Describe(pistol, "One tap, one shot. Hits twice as hard", ProjectPaths.PistolPicture);

            if (NeedsModel(ProjectPaths.RiflePrefab))
            {
                BuildGun("Gun_Rifle", ProjectPaths.RifleMesh, rifle, new Vector3(0f, 0.004f, 0.456f),
                    new Vector3(-0.026f, 0.004f, 0.02f), ProjectPaths.RiflePrefab);
            }

            if (NeedsModel(ProjectPaths.PistolPrefab))
            {
                BuildGun("Gun_Pistol", ProjectPaths.PistolMesh, pistol, new Vector3(0f, 0.012f, 0.131f),
                    new Vector3(-0.016f, 0.004f, 0f), ProjectPaths.PistolPrefab);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[WeaponAssetsBuilder] Weapons, loadout, view model profile and gun models are ready.");
        }

        private static WeaponDefinition LoadOrCreateWeapon(string path, System.Action<SerializedObject> tune)
        {
            var existing = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(path);
            if (existing != null) return existing;

            var weapon = EditorUtil.LoadOrCreate<WeaponDefinition>(path);
            var so = new SerializedObject(weapon);
            tune(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        /// <summary>Fills in the gun choice texts once; anything already written stays.</summary>
        private static void Describe(WeaponDefinition weapon, string tagline, string picture)
        {
            var so = new SerializedObject(weapon);
            if (string.IsNullOrEmpty(so.FindProperty("_tagline").stringValue)) Str(so, "_tagline", tagline);
            SerializedProperty texture = so.FindProperty("_picture");
            if (texture.objectReferenceValue == null) texture.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(picture);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>True if there is no prefab yet, or it is still one of the first version's box guns.</summary>
        private static bool NeedsModel(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return prefab == null || prefab.transform.Find("Grip") != null;
        }

        /// <summary>
        /// Root (GunModel) > Pose (how the gun is held) > model, Muzzle, Readout. Units are metres, +Z is the
        /// barrel. The pose turns the muzzle slightly left and up, so you look along the sight to the crosshair.
        /// </summary>
        private static void BuildGun(string name, string meshPath, WeaponDefinition weapon, Vector3 muzzle, Vector3 readout,
            string prefabPath)
        {
            GameObject source = ModelSetup.SetUpModel(meshPath);
            if (source == null) return;

            var root = new GameObject(name);
            var pose = new GameObject("Pose").transform;
            pose.SetParent(root.transform, false);
            pose.SetLocalPositionAndRotation(new Vector3(-0.004f, 0.011f, 0.14f), Quaternion.Euler(-6.5f, -3.2f, 0f));
            var model = (GameObject)PrefabUtility.InstantiatePrefab(source, pose);
            ModelSetup.NoShadows(model);

            Transform magazine = model.transform.Find("Magazine");
            if (magazine == null) Debug.LogError($"[WeaponAssetsBuilder] {meshPath} has no part called Magazine.");

            var gun = root.AddComponent<GunModel>();
            EditorUtil.Set(gun, "_weapon", weapon);
            EditorUtil.Set(gun, "_muzzle", Marker(pose, "Muzzle", muzzle));
            EditorUtil.Set(gun, "_readoutAnchor", Marker(pose, "Readout", readout));
            EditorUtil.Set(gun, "_magazine", magazine);

            ProjectPaths.EnsureFolderFor(prefabPath);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
        }

        private static Transform Marker(Transform parent, string name, Vector3 position)
        {
            var marker = new GameObject(name).transform;
            marker.SetParent(parent, false);
            marker.localPosition = position;
            return marker;
        }

        private static void Str(SerializedObject so, string name, string value) => so.FindProperty(name).stringValue = value;
        private static void Num(SerializedObject so, string name, float value) => so.FindProperty(name).floatValue = value;
        private static void Int(SerializedObject so, string name, int value) => so.FindProperty(name).intValue = value;
        private static void Enum(SerializedObject so, string name, int value) => so.FindProperty(name).enumValueIndex = value;
    }
}
