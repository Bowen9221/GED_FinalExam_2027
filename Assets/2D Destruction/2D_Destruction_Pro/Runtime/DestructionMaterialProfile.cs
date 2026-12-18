using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Reusable material response shared by any number of destructible objects.</summary>
    [CreateAssetMenu(menuName = "ERAGANX/2D Destruction/Material Profile")]
    public sealed class DestructionMaterialProfile : ScriptableObject
    {
        [Min(0.001f), Tooltip("Base fragment mass. Runtime splitting distributes this mass by fragment area.")] public float mass = 1f;
        [Tooltip("Selects Rigidbody2D or managed lightweight ballistic simulation.")] public FragmentPhysicsMode physicsMode;
        [Min(0f), Tooltip("Outward impulse applied when fragments are created.")] public float explosionForce = 12f;
        [Tooltip("Gravity multiplier applied to each fragment.")] public float gravityScale = 1f;
        [Min(0f), Tooltip("Linear velocity damping for fragments.")] public float linearDamping;
        [Min(0f), Tooltip("Angular velocity damping for fragments.")] public float angularDamping = 0.05f;
        [Min(0f), Tooltip("Maximum initial angular speed applied to fragments.")] public float angularSpeed = 90f;
        [Min(0f), Tooltip("Minimum impact force required before this profile accepts an impact.")] public float minimumImpactForce;
        [Min(0f), Tooltip("Fragment lifetime before return to pool when automatic reassembly is disabled.")] public float lifetime = 2f;
        [Min(0f), Tooltip("Duration of the fragment alpha fade at the end of its lifetime.")] public float fadeDuration = 0.25f;
        [Min(0f), Tooltip("Duration of the fragment scale-down at the end of its lifetime.")] public float scaleDownDuration = 0.25f;
        [Tooltip("Optional PhysicsMaterial2D assigned to fragment colliders.")] public PhysicsMaterial2D physicsMaterial;
        [Tooltip("Optional sound played when this material profile breaks.")] public AudioClip breakSound;
        [Range(0f, 1f), Tooltip("Playback volume for Break Sound.")] public float volume = 1f;

        /// <summary>Returns an actionable error without silently modifying a shared asset at runtime.</summary>
        public bool TryValidate(out string error)
        {
            if (!Positive(mass) || !NonNegative(explosionForce) || !ImpactData.Finite(gravityScale) ||
                !NonNegative(linearDamping) || !NonNegative(angularDamping) || !NonNegative(angularSpeed) ||
                !NonNegative(minimumImpactForce) || !NonNegative(lifetime) || !NonNegative(volume) || volume > 1f ||
                !NonNegative(fadeDuration) || !NonNegative(scaleDownDuration) ||
                (physicsMode != FragmentPhysicsMode.Rigidbody2D && physicsMode != FragmentPhysicsMode.Lightweight))
            {
                error = "Material profile needs finite physics values, positive mass, nonnegative force/damping/lifetime, and volume in [0,1].";
                return false;
            }
            error = null;
            return true;
        }

        private static bool Positive(float value) => ImpactData.Finite(value) && value > 0f;
        private static bool NonNegative(float value) => ImpactData.Finite(value) && value >= 0f;
    }
}
