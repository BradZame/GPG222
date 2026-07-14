using UnityEngine;

/// <summary>
/// Ensures only one instance of a MonoBehaviour exists at a time.
/// Automatically creates a new instance if none exists and prevents duplicates.
/// </summary>
/// <typeparam name="T">Type of Singleton (Game Manager / Audio Manager etc...)</typeparam>
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    #region Expand For Example Implementation 
    
    // public class ExampleManager : Singleton<ExampleManager> 
    
    #endregion
    
    private static T instance;

    /// <summary>
    /// Access the Singleton instance.
    /// Creates a new one if none exists in the scene.
    /// </summary>
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                // Look for an existing singleton in the scene 
                instance = FindFirstObjectByType<T>();
                if (instance == null)
                {
                    Debug.Log("no singleton found creating one");
                    var singletonObject = new GameObject(typeof(T).Name + " (Singleton)");
                    instance = singletonObject.AddComponent<T>();
                }
            }

            return instance;
        }
    }
    
    
    /// <summary>
    /// Ensures only one instance exists and persists it across scenes.
    /// Destroys duplicates automatically.
    /// </summary>
    protected virtual void Awake()
    {
        if (instance == null)
        {
            instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != null)
        {
            Destroy(gameObject);
        }
    }
}