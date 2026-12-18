using UnityEngine;
using UnityEngine.Pool;
using System.Collections;


public class PoolTarget : MonoBehaviour
{
    public IObjectPool<PoolTarget> Pool { get; set; }

    public string objName;


    // Add your custom properties here VVVVVV

    private Enemy enemy;

    //----------------------------------------------

    private void Start()
    {
    }

    private void OnEnable()
    {
        //Add any functions that need to work when the object is enabled
        //This could include physics calculations, lifetime, AI, Sounds, Animation, etc
    }
    private void OnDisable()
    {
        //Add any functions here that would reset the object back to its default state as if it were just instantiated.
        //If using a bullet, clear any hit references and reset velocity + Lifetime.
        //If using an enemy, reset health, animations, SFX, etc
        ResetLifetime();

    }

    private void Update()
    {

            ReturnToPool();
        
    }

    private void ReturnToPool()
    {
        Pool.Release(this);

        //Be sure to reference this in the logic that sets the object inactive, otherwise it will not be called
    }

    void ResetLifetime()
    {
        lifetime = 3f;
    }
}
