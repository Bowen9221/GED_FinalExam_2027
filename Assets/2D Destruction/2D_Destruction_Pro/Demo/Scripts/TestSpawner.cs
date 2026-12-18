using UnityEngine;


namespace ERAGANX.DestructionPro.Demo
{
    public class TestSpawner : MonoBehaviour
    {
        public GameObject objectToSpawn;
        public float spawnRate = 2f;


        void Start()
        {
            InvokeRepeating("SpawnObject", 0.5f, spawnRate);
        }

        void SpawnObject()
        {
            Vector3 spawnPos = new Vector3(0, transform.position.y, transform.position.z);

            Instantiate(objectToSpawn, spawnPos, Quaternion.identity);
        }
    }
}