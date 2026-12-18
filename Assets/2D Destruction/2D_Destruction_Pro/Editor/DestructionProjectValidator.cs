using UnityEditor;
using UnityEngine;

namespace ERAGANX.DestructionPro.EditorScripts
{
    /// <summary>Read-only validation of product profiles, prefab components and currently loaded scene objects.</summary>
    public static class DestructionProjectValidator
    {
        [MenuItem("Tools/2D Destruction/Validate Profiles, Prefabs and Open Scenes")]
        public static void Validate()
        {
            int errors = 0, checkedCount = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:DestructionMaterialProfile"))
            {
                var profile = AssetDatabase.LoadAssetAtPath<DestructionMaterialProfile>(AssetDatabase.GUIDToAssetPath(guid));
                checkedCount++;
                if (profile.TryValidate(out string message)) continue;
                errors++;
                Debug.LogError("2D Destruction: " + message, profile);
            }
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab == null) continue;
                foreach (var component in prefab.GetComponentsInChildren<Destructible2D>(true))
                {
                    checkedCount++;
                    if (Check(component)) errors++;
                }
            }
            foreach (var component in Object.FindObjectsByType<Destructible2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                checkedCount++;
                if (Check(component)) errors++;
            }
            Debug.Log($"2D Destruction validation: {checkedCount} profiles/components checked; {errors} configuration errors. Closed scenes are not opened or modified.");
        }

        private static bool Check(Destructible2D component)
        {
            if (!component.TryValidate(out string message))
            {
                Debug.LogError("2D Destruction: " + message, component);
                return true;
            }
            if (LayerMask.NameToLayer(component.fragmentLayerName) < 0)
                Debug.LogWarning("2D Destruction: fragment layer is missing; the object's layer will be used. Create the layer or select an existing layer name.", component);
            return false;
        }
    }
}
