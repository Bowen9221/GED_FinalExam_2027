using System;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>World-space impact. SourceId is application-defined; the core does not interpret weapon types.</summary>
    [Serializable]
    public struct ImpactData
    {
        public Vector2 Position;
        public Vector2 Direction;
        public float Force;
        public float Radius;
        public int SourceId;

        /// <summary>Rejects invalid values before they enter geometry or physics calculations.</summary>
        public bool IsValid => Finite(Position.x) && Finite(Position.y) && Finite(Direction.x) &&
            Finite(Direction.y) && Finite(Force) && Finite(Radius) && Force >= 0f && Radius >= 0f;

        internal static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }

    /// <summary>Independent of projectile, progression and save systems.</summary>
    public interface IDestructible
    {
        void ApplyImpact(ImpactData impact);
        void Reassemble();
    }
}
