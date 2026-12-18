using System;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    public enum FragmentPhysicsMode { Rigidbody2D, Lightweight }

    /// <summary>Unity-object-free state for simulation backends.</summary>
    [Serializable]
    public struct FragmentMotion
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Rotation;
        public float AngularVelocity;
        public float Age, Lifetime;
        public int Expired;
    }

    /// <summary>Ballistic managed integration. Lightweight fragments do not collide with the scene.</summary>
    public static class FragmentSimulation
    {
        /// <summary>Advances a state by a finite nonnegative timestep, using stable exponential damping.</summary>
        public static void Step(ref FragmentMotion state, Vector2 gravity, float drag, float angularDrag, float deltaTime)
        {
            if (!ImpactData.Finite(deltaTime) || deltaTime < 0f || !ImpactData.Finite(drag) || drag < 0f ||
                !ImpactData.Finite(angularDrag) || angularDrag < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), "Timestep and damping must be finite and nonnegative.");
            if (deltaTime == 0f) return;
            state.Velocity = (state.Velocity + gravity * deltaTime) * Mathf.Exp(-drag * deltaTime);
            state.Position += state.Velocity * deltaTime;
            state.AngularVelocity *= Mathf.Exp(-angularDrag * deltaTime);
            state.Rotation += state.AngularVelocity * deltaTime;
            state.Age += deltaTime;
            state.Expired = state.Age >= state.Lifetime ? 1 : 0;
        }

        /// <summary>Linear end-of-life interpolation; zero duration leaves the value at one until expiry.</summary>
        public static float RemainingFraction(float age, float lifetime, float transitionDuration)
        {
            if (age >= lifetime) return 0f;
            if (transitionDuration <= 0f) return 1f;
            return Mathf.Clamp01((lifetime - age) / transitionDuration);
        }
    }
}
