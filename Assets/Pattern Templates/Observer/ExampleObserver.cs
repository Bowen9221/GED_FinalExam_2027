using UnityEngine;

public class ExampleObserver : Observer //Observer is the listener waiting to hear from the broadcasters (Customer waiting for store email)
{
    //Hold a reference to each Subject created
    private ExampleSubject _exampleSubject;
    private string healthText; //placeholder for testing

    private void Awake()
    {
        _exampleSubject = FindAnyObjectByType<ExampleSubject>(); //Set reference to Subjects
    }
    public override void Notify(Subject subject) //called by the subject when something changes
    {
        if (!_exampleSubject)
            _exampleSubject = subject.GetComponent<ExampleSubject>();

        if (_exampleSubject)
        {
            healthText = "Remaining Health: " + _exampleSubject.health.ToString();
            Debug.Log(healthText);
        }
        // Use this method to update your methods inside of the observer like the example above

        // Instead of hosting the PlayerGUI on the Player Class, host it on a PLAYERGUI observer class so Player isn't constantly updating its UI.
    }

    private void OnGUI() //Example process for testing purposes. My understanding is that this could be on a subject and it would still update the observer
    {
        if (GUILayout.Button("Take Damage") && _exampleSubject)
            _exampleSubject.TakeDamage();
        GUILayout.Label(healthText);
    }

    // In other words, the subject owns the logic, the observer reads it and updates the display
}

