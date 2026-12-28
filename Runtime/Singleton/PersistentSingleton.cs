using UnityEngine;

namespace PsigenVision.Utilities.Singleton
{
    /// <summary>
    /// Provides a generic persistent singleton base for Unity components.
    /// </summary>
    /// <typeparam name="T">
    /// The component type managed as the singleton instance.
    /// </typeparam>
    /// <remarks>
    /// Ensures that only one instance of the specified component type remains active while the application is playing.
    /// The surviving instance is marked to persist across scene loads. Duplicate instances are destroyed during initialization.
    /// If no instance exists when requested, one is located in the scene or created automatically on a new GameObject.
    /// </remarks>
    public class PersistentSingleton<T>: MonoBehaviour where T : Component
    {
        //Only works on game objects at the root level
        /// <summary>
        /// Determines whether this singleton detaches its transform from any parent during Awake before being marked as persistent.
        /// </summary>
        /// <remarks>
        /// Enable this when the singleton may be placed under another object in the scene hierarchy but must become a root object for persistence across scene loads. If disabled, the object keeps its current parent relationship.
        /// </remarks>
        public bool AutoUnparentOnAwake = true;

        /// <summary>
        /// Stores the current singleton component instance for this generic type.
        /// </summary>
        protected static T instance;

        /// <summary>
        /// Gets a value indicating whether the singleton instance has already been assigned.
        /// </summary>
        /// <value>
        /// <c>true</c> if an instance currently exists; otherwise, <c>false</c>.
        /// </value>
        public static bool HasInstance => instance != null;

        /// <summary>
        /// Gets the current singleton instance without creating or searching for one.
        /// </summary>
        /// <return>The existing singleton instance, or null if no instance is currently assigned.</return>
        public static T TryGetInstance() => HasInstance ? instance : null;

        /// <summary>
        /// Gets the active singleton instance of the component, locating an existing instance in the scene or creating one if none exists.
        /// </summary>
        /// <value>
        /// The singleton instance of the component type.
        /// </value>
        /// <remarks>
        /// If no instance has been assigned, the scene is searched for an existing component of the singleton type. When no existing component is found, a new root GameObject is created and the component is added to it.
        /// </remarks>
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<T>();
                    if (instance == null)
                    {
                        var go = new GameObject(typeof(T).Name + " Auto-Generated");
                        instance = go.AddComponent<T>();
                    }
                }
                
                return instance;
            }
        }

        /// <summary>
        /// Initializes the persistent singleton instance during play mode, preserves the first instance across scene loads, and removes duplicate instances.
        /// </summary>
        protected virtual void Awake()
        {
            if (!Application.isPlaying) return;

            if (AutoUnparentOnAwake) transform.SetParent(null);

            if (instance == null || instance == this as T)
            {
                instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
            else Destroy(gameObject);
        }
    }
}