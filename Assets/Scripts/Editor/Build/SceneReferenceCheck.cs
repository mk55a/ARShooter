using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// Finds empty object links in a scene, so a builder never reports success for a scene that fails in Play Mode.
    /// It checks every serialized link on the project's own components (fields whose tooltip starts with
    /// "Optional" may stay empty) and the panel settings and layout of each UIDocument.
    /// </summary>
    public static class SceneReferenceCheck
    {
        private const string ProjectNamespace = "ARShooter";

        [MenuItem("ARShooter/Check/Empty Links In Open Scene")]
        private static void CheckOpenScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            int empty = ReportEmptyReferences(scene);
            if (empty == 0) Debug.Log($"[SceneReferenceCheck] {scene.name}: no empty links.");
        }

        /// <summary>Logs one error per empty link and returns how many there were.</summary>
        public static int ReportEmptyReferences(Scene scene)
        {
            int empty = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component == null) continue;

                    if (component is UIDocument document)
                    {
                        empty += Require(document, document.panelSettings, "Panel Settings");
                        empty += Require(document, document.visualTreeAsset, "Source Asset");
                        continue;
                    }

                    string ns = component.GetType().Namespace;
                    if (ns == null || !ns.StartsWith(ProjectNamespace)) continue;
                    empty += CheckFields(component);
                }
            }

            return empty;
        }

        private static int CheckFields(MonoBehaviour component)
        {
            int empty = 0;
            var so = new SerializedObject(component);
            SerializedProperty property = so.GetIterator();
            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (property.name == "m_Script") continue;
                if (property.objectReferenceValue != null) continue;
                if (IsOptional(component, property.name)) continue;

                Debug.LogError($"[SceneReferenceCheck] {component.GetType().Name} on '{component.name}': " +
                               $"'{property.displayName}' is empty.", component);
                empty++;
            }

            return empty;
        }

        private static bool IsOptional(MonoBehaviour component, string fieldName)
        {
            FieldInfo field = component.GetType()
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            var tooltip = field?.GetCustomAttribute<TooltipAttribute>();
            return tooltip != null && tooltip.tooltip.StartsWith("Optional");
        }

        private static int Require(Object owner, Object value, string label)
        {
            if (value != null) return 0;
            Debug.LogError($"[SceneReferenceCheck] {owner.GetType().Name} on '{owner.name}': '{label}' is empty.", owner);
            return 1;
        }
    }
}
