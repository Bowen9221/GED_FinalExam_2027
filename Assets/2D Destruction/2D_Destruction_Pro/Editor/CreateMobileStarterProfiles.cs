using UnityEditor;
using UnityEngine;

namespace ERAGANX.DestructionPro.EditorScripts
{
    /// <summary>Creates bounded starter settings; values are configuration guidance, not a device performance claim.</summary>
    public static class CreateMobileStarterProfiles
    {
        private const string Folder = "Assets/2DDestructionPro/Profiles";

        [MenuItem("Tools/2D Destruction/Create Mobile-Oriented Starter Profiles")]
        public static void Create()
        {
            EnsureFolder();
            DestructionMaterialProfile material = AssetDatabase.LoadAssetAtPath<DestructionMaterialProfile>(Folder + "/MobileManagedMaterialProfile.asset");
            if (material == null)
            {
                material = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
                material.physicsMode = FragmentPhysicsMode.Lightweight;
                material.gravityScale = 1f;
                material.lifetime = 3f;
                material.fadeDuration = 0.35f;
                material.scaleDownDuration = 0.35f;
                AssetDatabase.CreateAsset(material, Folder + "/MobileManagedMaterialProfile.asset");
            }

            DestructionPerformanceProfile profile = AssetDatabase.LoadAssetAtPath<DestructionPerformanceProfile>(Folder + "/MobileOrientedProfile.asset");
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<DestructionPerformanceProfile>();
                profile.gridColumns = 3;
                profile.gridRows = 3;
                profile.gridJitter = 0.08f;
                profile.maximumGridFragments = 36;
                profile.poolPrewarm = 8;
                profile.poolCapacity = 96;
                profile.allowPoolExpansion = false;
                profile.materialProfile = material;
                AssetDatabase.CreateAsset(profile, Folder + "/MobileOrientedProfile.asset");
            }

            AssetDatabase.SaveAssets();
            Selection.activeObject = profile;
            EditorGUIUtility.PingObject(profile);
            Debug.Log("Created or reused mobile-oriented starter profiles. These settings are not a substitute for target-device testing.", profile);
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/2DDestructionPro")) AssetDatabase.CreateFolder("Assets", "2DDestructionPro");
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/2DDestructionPro", "Profiles");
        }
    }
}
