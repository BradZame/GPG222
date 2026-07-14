using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// A base class that inherits Unity Netcode functionality and
/// uses the Observer Pattern to let objects subscribe and receive events
/// </summary>
public abstract class NetworkSubject<N, D> : NetworkBehaviour
{

    #region Expand For Example Implementation 

/*

public class SubjectExample : Subject<string, None>
{
    [SerializeField] BoxCollider2D boxCollider2D;

   void Start()
   {
      // Start logic here
   }


    void OnTriggerEnter2D(Collider2D other)   // Example: Trigger an event
    {
        NotifyObservers("PlayerHit", new None());
    }
}

*/

    #endregion
    
    private readonly List<INetworkObserver<N, D>> observers = new List<INetworkObserver<N, D>>();

    #region Add / Remove to observers list
    
    /// <summary>
    /// Adds an observer to the Subject 
    /// </summary>
    public void AddObserver(INetworkObserver<N, D> observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
    }

    /// <summary>
    /// Removes an observer from Subject 
    /// </summary>
    public void RemoveObserver(INetworkObserver<N, D> observer)
    {
        observers.Remove(observer);
    }
    
    #endregion

    /// <summary>
    /// Notifies all registered observers of an event 
    /// </summary>
    /// <param name="name">Event name</param>
    /// <param name="data">Additional data about the event</param>
    protected void NotifyObservers(N name, D data)
    {
        Debug.Log($"{GetType().Name} sending {name}. Observers: {observers.Count}");

        foreach (var observer in observers)
        {
            Debug.Log($"Sending to: {observer.GetType().Name}");
            observer.OnNotify(name, data);
        }
    }
}

/// <summary>
/// Used when no extra data is needed in the observer pattern.
/// </summary>
public struct None { }
