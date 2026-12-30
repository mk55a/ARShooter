using UnityEditor;
using UnityEngine;

namespace ARShooter.EditorTools
{
    /// <summary>Small helpers shared by the builders.</summary>
    public static class EditorUtil
    {
        /// <summary>Sets a private serialized field (e.g. "_loadout") and saves it on the object.</summary>
        public static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"{target.GetType().Name} has no serialized field '{field}'.", target);
                return;
            }

            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"{target.GetType().Name} has no serialized field '{field}'.", target);
                return;
            }

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Like <see cref="Set"/>, but keeps whatever is already in the field.</summary>
        public static void SetIfEmpty(Object target, string field, Object value)
        {
            SerializedProperty property = new SerializedObject(target).FindProperty(field);
            if (property != null && property.objectReferenceValue != null) return;
            Set(target, field, value);
            EditorUtility.SetDirty(target);
        }

        /// <summary>A sound made by Tools/Sounds/make_sounds.js.</summary>
        public static AudioClip LoadSound(string name)
        {
            string path = $"{ProjectPaths.AudioFolder}/{name}.wav";
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) Debug.LogError($"[EditorUtil] Sound missing at {path}. Run: node Tools/Sounds/make_sounds.js");
            return clip;
        }

        /// <summary>Loads the asset at path, or creates and saves a new one there.</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            ProjectPaths.EnsureFolderFor(path);
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
