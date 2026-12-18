using UnityEngine;


namespace ERAGANX.DestructionPro.Demo
{
    public class TestPlayer : MonoBehaviour
    {
        private Mobile2DExploder exploder;
        public float respawnDelay = 2.0f;
        public bool isInvisible = true;

        void Start()
        {
            exploder = GetComponent<Mobile2DExploder>();
        }

        public void HandleRespawn()
        {
            Invoke("DoManualReset", respawnDelay);
        }

        void DoManualReset()
        {
            exploder.ManualReset();
            isInvisible = true;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Finish") && isInvisible)
            {
                isInvisible = false;
                exploder.Explode();
                HandleRespawn();
            }
        }
    }
}