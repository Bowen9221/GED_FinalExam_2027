using UnityEngine;

namespace ERAGANX.DestructionPro.Demo
{
    public class TestHardBox : MonoBehaviour
    {
        private void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}