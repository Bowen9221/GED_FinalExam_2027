using System.Collections;
using UnityEngine;

namespace ERAGANX.DestructionPro.Demo
{
    public class TestSoftBox : MonoBehaviour
    {
        [SerializeField] private Mobile2DExploder exploder;


        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                exploder.Explode();
                StartCoroutine(DestroyAfterExplode());
            }
        }

        IEnumerator DestroyAfterExplode()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject);
        }
    }
}