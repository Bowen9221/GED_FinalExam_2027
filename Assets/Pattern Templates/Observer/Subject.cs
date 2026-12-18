using System.Collections;
using UnityEngine;

public abstract class Subject : MonoBehaviour // Don't need to change this class at all
{
    private readonly
         ArrayList _observers = new ArrayList();

    protected void Attach(Observer observer)
    {
        _observers.Add(observer);
    }
    protected void Detach(Observer observer)
    {
        _observers.Remove(observer);
    }
    protected void NotifyObservers()
    {
        foreach (Observer observer in _observers)
        {
            observer.Notify(this);
            Debug.Log("Notified");
            //Disable Debug for final submission. Use for testing purposes only
        }
    }
}
