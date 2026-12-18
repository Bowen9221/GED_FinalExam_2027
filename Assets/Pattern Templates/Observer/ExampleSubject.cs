using UnityEngine;

public class ExampleSubject : Subject // The subject is the client object that is notifying when an event happens (The store notifying customers for reference)
{
    // Placeholder Variables. Change at will
    public float GetCurrentHealth { get { return health; } }
    public float health = 10f;

    //Get a reference to each class that inherits from observer
    ExampleObserver _exampleObserver; 

    private void Awake() //Set references so they aren't null when trying to notify the observers
    {
        _exampleObserver = FindAnyObjectByType<ExampleObserver>();
    }

    private void OnEnable() //Attach the observers to our ArrayList in the parent class
    {
        if (_exampleObserver)
            Attach(_exampleObserver);
    }

    private void OnDisable() //Detach the observers from our ArrayList in the parent class
    {
        if (_exampleObserver)
            Detach(_exampleObserver);
    }
    public void TakeDamage() //Testing Function, replace with gameplay Logic
    {
        health--;
        NotifyObservers(); //Notifies the listening observers that a change has happened // MUST be called for anything to change
    }

    private void Update() //Testing Function, Replace with Gameplay Logic
    {
        if (health <= 0f)
            ResetHealth();
    }

    void ResetHealth() //Testing Function, Replace with Gameplay Logic
    {
            health = 10f;
    }
    
}
