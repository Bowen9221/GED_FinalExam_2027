using UnityEngine;

public class DirtyFlag : MonoBehaviour //This is an example of how a dirty flag can be used to prevent things from being updated constantly when not needing to be
{
    public delegate void OnHealthChangedDelegate(float newHealth);
    public event OnHealthChangedDelegate OnHealthChanged;

    private float _health = 3;
    private bool _isDirty = true;

    public float Health { get { return _health;} set { if (_health != value) _health = value; SetDirty(); } } // Sets the value of _health and sets the bool as dirty

        private void SetDirty() // Triggers the dirty flag invoking the event created at the beginning
        {
            _isDirty = true;
            OnHealthChanged?.Invoke(_health);
        }

    private void Update()
    {
        // Put all methods that don't need constant updates under this if statement to ensure they aren't updated when the flag is clean 
        // (AKA when it hasn't been changed)
        if (_isDirty) // Simulates an event that happens when the flag is dirty
        {
            Debug.Log("Updating internal state with health: " + _health);
            _isDirty = false;
        }

        if (Input.GetKeyDown(KeyCode.L)) // Simple test to update the dirty flag with random values
            Health = Random.Range(1, 20);
    }
}
