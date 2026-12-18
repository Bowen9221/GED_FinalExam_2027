using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Reusable preset for applying Lite grid, pool, and physics defaults.</summary>
    [CreateAssetMenu(menuName = "ERAGANX/2D Destruction/Mobile-Oriented Performance Profile")]
    public sealed class DestructionPerformanceProfile : ScriptableObject
    {
        [Header("Grid defaults")]
        [Min(1), Tooltip("Recommended grid columns applied to a destructible when this profile is applied.")] public int gridColumns = 3;
        [Min(1), Tooltip("Recommended grid rows applied to a destructible when this profile is applied.")] public int gridRows = 3;
        [Range(0f, 0.5f), Tooltip("Recommended grid boundary jitter applied to the destructible.")] public float gridJitter = 0.08f;
        [Min(1), Tooltip("Maximum grid pieces allowed when applying this profile. This is a preset value, not a product-wide limit or device performance guarantee.")] public int maximumGridFragments = 4096;

        [Header("Pool defaults")]
        [Min(0), Tooltip("Number of fragment objects to prewarm when this profile is applied.")] public int poolPrewarm = 8;
        [Min(1), Tooltip("Total fragment pool capacity assigned when this profile is applied.")] public int poolCapacity = 96;
        [Tooltip("When enabled, the fragment pool may grow up to Pool Capacity during gameplay.")] public bool allowPoolExpansion;

        [Header("Optional shared settings")]
        [Tooltip("Optional material/physics profile assigned to the destructible when this profile is applied.")] public DestructionMaterialProfile materialProfile;

        /// <summary>Applies this preset to one object and its existing pool. Referenced profile assets are not modified.</summary>
        public bool ApplyTo(Destructible2D target)
        {
            if (target == null) return false;
            int maxGrid = Mathf.Max(1, maximumGridFragments);
            int columns = Mathf.Clamp(gridColumns, 1, maxGrid);
            int rows = Mathf.Clamp(gridRows, 1, maxGrid);
            if ((long)columns * rows > maxGrid) rows = Mathf.Max(1, maxGrid / columns);

            target.columns = columns;
            target.rows = rows;
            target.jitter = Mathf.Clamp(gridJitter, 0f, 0.5f);
            if (materialProfile != null) target.materialProfile = materialProfile;
            FragmentPool pool = target.GetComponent<FragmentPool>();
            if (pool != null)
            {
                pool.maximumSize = Mathf.Max(1, poolCapacity);
                pool.poolSize = Mathf.Clamp(poolPrewarm, 0, pool.maximumSize);
                pool.autoExpand = allowPoolExpansion;
            }
            return true;
        }
    }
}
