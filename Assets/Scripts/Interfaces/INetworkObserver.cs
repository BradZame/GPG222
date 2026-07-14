using UnityEngine;

/// <summary>
/// Defines a Network observer for the Observer design pattern.
/// Implement this interface to receive event notifications from a Subject.
/// Used in conjunction with "NetworkSubject" script 
/// </summary>
/// <typeparam name="N">Observer event trigger name (string / enum)</typeparam>
/// <typeparam name="D">Additional data related to the event (Vector 3 etc.)...Use "None" for events without associated data.</typeparam>
public interface INetworkObserver<N, D>
{
    void OnNotify(N name, D data);
}

#region Expand For Example Implementation 

/*

public class ExampleClass : MonoBehaviour, IObserver<string, None>
{
   [SerializeField] SubjectExample subject;

  void Start()
  {
    subject.AddObserver(this);
  }

   public void OnNotify(string name, None data)
   {
       if (name == "ExampleEvent")
       {
           // Example Function
       }
   }

   private void OnDestroy()
   {
       subject.RemoveObserver(this);
   }
}

*/

#endregion