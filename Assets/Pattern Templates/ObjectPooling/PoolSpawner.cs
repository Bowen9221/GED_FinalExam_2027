using UnityEngine;

public class PoolSpawner : MonoBehaviour
{
    private ObjectPooling _pool;

    private void Start()
    {
        _pool = FindAnyObjectByType<ObjectPooling>();
    }

    // This is a default Input for testing purposes. In here would likely be your spawning logic which could be called by your Observer (EventHandler)
}
