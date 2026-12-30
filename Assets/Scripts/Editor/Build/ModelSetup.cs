using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// Import settings for the models and pictures, and the materials the models use. The material names come
    /// from Blender (Tools/Models); each is linked to a material in Art/Materials that you can edit.
    /// </summary>
    public static class ModelSetup
    {
        private const string Folder = "Assets/Art/Materials/";

        public static GameObject SetUpModel(string path)
        {
            if (AssetImporter.GetAtPath(path) is not ModelImporter importer)
            {
                Debug.LogError($"[ModelSetup] Model missing at {path}.");
                return null;
            }

            importer.importAnimation = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            // Real AR scenes have little to reflect, so metal is kept lighter and less metallic than in Blender.
            Link(importer, "metal", "Gun_Metal", new Color(0.17f, 0.19f, 0.22f), 0.45f, 0.62f);
            Link(importer, "poly", "Gun_Grip", new Color(0.13f, 0.14f, 0.155f), 0f, 0.35f);
            Link(importer, "steel", "Gun_Steel", new Color(0.62f, 0.66f, 0.72f), 0.7f, 0.75f);
            Link(importer, "shell", "Gun_Shell", new Color(0.21f, 0.235f, 0.28f), 0.4f, 0.6f);
            Link(importer, "plate", "Gun_Plate", new Color(0.7f, 0.75f, 0.8f), 0.1f, 0.6f);
            Link(importer, "hole", "Gun_Hole", new Color(0.02f, 0.02f, 0.025f), 0f, 0.1f);
            Link(importer, "glow", "Gun_Glow", Color.black, 0f, 0.5f, new Color(0.2f, 0.72f, 1.1f));
            Link(importer, "glass", "Gun_Glass", new Color(0.35f, 0.8f, 1f, 0.16f), 0f, 0.9f, null, true);
            Link(importer, "enemy_dark", "Target_Dark", new Color(0.13f, 0.11f, 0.1f), 0.3f, 0.6f);
            Link(importer, "enemy_glow", "Target_Glow", Color.black, 0f, 0.5f, new Color(1.2f, 0.2f, 0.03f));
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        public static void SetUpPictures()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ProjectPaths.PicturesFolder }))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                if (importer.npotScale == TextureImporterNPOTScale.None && importer.alphaIsTransparency) continue;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
        }

        /// <summary>Held and floating things get no shadows: there is no virtual floor to catch them.</summary>
        public static void NoShadows(GameObject root)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        public static Material LoadOrCreateShaderMaterial(string path, string shader)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            ProjectPaths.EnsureFolderFor(path);
            material = new Material(AssetDatabase.LoadAssetAtPath<Shader>(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void Link(ModelImporter importer, string blenderName, string asset, Color color, float metallic,
            float smoothness, Color? glow = null, bool seeThrough = false)
        {
            string path = Folder + asset + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetColor("_BaseColor", color);
                material.SetFloat("_Metallic", metallic);
                material.SetFloat("_Smoothness", smoothness);
                if (glow.HasValue)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", glow.Value);
                    material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;   // without it URP turns the glow off
                }

                if (seeThrough)
                {
                    material.SetFloat("_Surface", 1f);
                    UnityEditor.BaseShaderGUI.SetMaterialKeywords(material);
                }

                ProjectPaths.EnsureFolderFor(path);
                AssetDatabase.CreateAsset(material, path);
            }

            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), blenderName), material);
        }
    }
}
