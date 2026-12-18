using UnityEngine;
using UnityEngine.Pool;

public class ObjectPooling : MonoBehaviour
{
    public int maxPoolSize = 20; //Default number, can change if needed
    public int stackDefaultCapacity = 20;

    [SerializeField]
    private GameObject _prefab;

    private void Awake()
    {
        Spawn();
    }
    public IObjectPool<PoolTarget> Pool
    { get
        {
            if (_pool == null)
            {
                _pool = new ObjectPool<PoolTarget>(
                    CreatedPooledItem,
                    OnTakeFromPool,
                    OnReturnedToPool,
                    OnDestroyPooledObject,
                    true,
                    stackDefaultCapacity,
                    maxPoolSize);
            }
            return _pool;
        }
    }

    private IObjectPool<PoolTarget> _pool;

    private PoolTarget CreatedPooledItem()
    {
        var go = Instantiate(_prefab);

        PoolTarget target = go.AddComponent<PoolTarget>();

        go.name = target.objName; // Change the name depending on whatever the object is spawning
        target.Pool = Pool;

        return target;
    }

    private void OnReturnedToPool(PoolTarget target)
    {
        target.gameObject.SetActive(false);
    }
    private void OnTakeFromPool(PoolTarget target)
    {
        target.gameObject.SetActive(true);
    }
    private void OnDestroyPooledObject(PoolTarget target)
    {
        Destroy(target.gameObject);
    }

    public void Spawn()
    {
        var amount = Random.Range(1, 10);

        for (int i = 0; i < maxPoolSize; i++)
        {
            var target = Pool.Get();

            target.transform.position = Random.insideUnitCircle * 10; //Change '10' to a custom variable or different number to increase spawn radius

            // You could also use an array of transforms for predetermined spawn positions
            // You could also use a custom socket to spawn the prefab in a desired spot for something like a bullet
        }
    }
}
