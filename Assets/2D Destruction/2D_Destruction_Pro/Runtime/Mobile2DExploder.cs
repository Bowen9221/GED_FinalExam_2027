using System;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Compatibility component name retained for existing scenes, prefabs and scripts.</summary>
    [AddComponentMenu("ERAGANX/Destruction Pro/Mobile 2D Exploder")]
    public partial class Mobile2DExploder : Destructible2D
    {
        public new event Action<Mobile2DExploder> Destroyed;
        public new event Action<Mobile2DExploder> Restored;

        protected override void RaiseDestroyed()
        {
            base.RaiseDestroyed();
            Notify(Destroyed);
        }

        protected override void RaiseRestored()
        {
            base.RaiseRestored();
            Notify(Restored);
        }

        private void Notify(Action<Mobile2DExploder> handlers)
        {
            if (handlers == null) return;
            foreach (Action<Mobile2DExploder> handler in handlers.GetInvocationList())
                try { handler(this); } catch (Exception exception) { Debug.LogException(exception, this); }
        }

    }
}
