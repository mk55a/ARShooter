using System.IO;
using UnityEditor;

namespace ARShooter.EditorTools
{
    /// <summary>Every asset path the editor tools read or write, in one place.</summary>
    public static class ProjectPaths
    {
        public const string RendererSettingsFolder = "Assets/Settings";
        public const string XRSettingsFolder = "Assets/XR/Settings";
        public const string ARCoreSettings = XRSettingsFolder + "/ARCoreSettings.asset";

        public const string RifleWeapon = "Assets/Tuning/Weapons/Weapon_Rifle.asset";
        public const string PistolWeapon = "Assets/Tuning/Weapons/Weapon_Pistol.asset";
        public const string Loadout = "Assets/Tuning/Weapons/Loadout.asset";
        public const string ViewModelProfile = "Assets/Tuning/ViewModelProfile.asset";

        public const string AimTuning = "Assets/Tuning/AimTuning.asset";
        public const string StudioReflection = "Assets/Art/Lighting/Studio_Reflection.cubemap";
        public const string GunGlowMaterial = "Assets/Art/Materials/Gun_Glow.mat";

        public const string GunBodyMaterial = "Assets/Art/Materials/Gun_Body.mat";
        public const string GunDarkMaterial = "Assets/Art/Materials/Gun_Dark.mat";
        public const string GunAccentMaterial = "Assets/Art/Materials/Gun_Accent.mat";
        public const string FxGlowShader = "Assets/Art/Shaders/FxGlow.shader";
        public const string FxGlowMaterial = "Assets/Art/Materials/Fx_Glow.mat";
        public const string FxTrailMaterial = "Assets/Art/Materials/Fx_Trail.mat";

        public const string RiflePrefab = "Assets/Prefabs/Guns/Gun_Rifle.prefab";
        public const string PistolPrefab = "Assets/Prefabs/Guns/Gun_Pistol.prefab";

        public const string RifleMesh = "Assets/Art/Models/Gun_Rifle.fbx";
        public const string PistolMesh = "Assets/Art/Models/Gun_Pistol.fbx";
        public const string TargetMesh = "Assets/Art/Models/PracticeTarget.fbx";
        public const string RiflePicture = "Assets/Art/Pictures/Gun_Rifle_Side.png";
        public const string PistolPicture = "Assets/Art/Pictures/Gun_Pistol_Side.png";
        public const string PicturesFolder = "Assets/Art/Pictures";
        public const string CoverGridShader = "Assets/Art/Shaders/CoverGrid.shader";
        public const string CoverGridMaterial = "Assets/Art/Materials/Cover_Grid.mat";
        public const string TargetDarkMaterial = "Assets/Art/Materials/Target_Dark.mat";
        public const string TargetGlowMaterial = "Assets/Art/Materials/Target_Glow.mat";
        public const string TargetPrefab = "Assets/Prefabs/Targets/PracticeTarget.prefab";
        public const string CoverPlanePrefab = "Assets/Prefabs/World/CoverPlane.prefab";
        public const string TiltReloadTuning = "Assets/Tuning/TiltReloadTuning.asset";
        public const string TargetTuning = "Assets/Tuning/Targets/PracticeTarget.asset";
        public const string HitFeel = "Assets/Tuning/Targets/HitFeel.asset";
        public const string AudioFolder = "Assets/Audio";
        public const string PlayerTuning = "Assets/Tuning/PlayerTuning.asset";
        public const string ScanTuning = "Assets/Tuning/ScanTuning.asset";
        public const string MenuUxml = "Assets/UI/Menu/SoloMenu.uxml";

        public const string HudUxml = "Assets/UI/Hud/Hud.uxml";
        public const string Theme = "Assets/UI/ARShooterRuntimeTheme.tss";
        public const string PanelSettings = "Assets/UI/HudPanel.asset";

        public const string SoloScene = "Assets/Scenes/Solo.unity";

        /// <summary>Creates the folder (and parents) through the AssetDatabase so .meta files are made.</summary>
        public static void EnsureFolder(string folder)
        {
            folder = folder.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        public static void EnsureFolderFor(string assetPath) =>
            EnsureFolder(Path.GetDirectoryName(assetPath)?.Replace('\\', '/'));
    }
}
