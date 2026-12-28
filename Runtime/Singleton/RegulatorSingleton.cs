using UnityEngine;

namespace PsigenVision.Utilities.Singleton
{
    /// <summary>
    /// Provides a persistent Unity singleton base that regulates duplicate instances of the specified component type.
    /// It will destroy any other older components of the same type it finds on awake
    /// </summary>
    /// <typeparam name="T">
    /// The component type managed as a singleton. The type must derive from <see cref="UnityEngine.Component"/>.
    /// </typeparam>
    /// <remarks>
    /// Ensures a single active instance of the component exists during play mode. If no instance is available when requested,
    /// one is located in the scene or created on a hidden, non-saved GameObject. During awakening, the instance is marked to
    /// persist across scene loads and older duplicate instances of the same component type are destroyed.
    /// Derived classes that override Awake should call the base implementation to preserve singleton regulation behavior.
    /// </remarks>
    public class RegulatorSingleton<T> : MonoBehaviour where T : Component
    {
        /// <summary>
        /// Stores the cached singleton component instance for the regulator type.
        /// </summary>
        /// <remarks>
        /// This field is shared per closed generic type and is used by the singleton accessors to determine whether an instance already exists or must be located or created.
        /// </remarks>
        protected static T instance;

        /// <summary>
        /// Gets a value indicating whether a singleton instance is currently registered.
        /// </summary>
        /// <value>
        /// true if the backing singleton instance reference is not null; otherwise, false.
        /// </value>
        public static bool HasInstance => instance != null;

        /// <summary>
        /// Gets the current singleton instance without creating or searching for one.
        /// </summary>
        /// <return>The existing singleton instance, or null if no instance is currently assigned.</return>
        public static T TryGetInstance() => HasInstance ? instance : null;

        //Have each of these singletons keep track of when they were created
        /// <summary>
        /// Gets the Unity play time at which this singleton instance was initialized.
        /// </summary>
        /// <value>
        /// The value of <c>Time.time</c> captured during <c>Awake</c>, used to compare instance creation order.
        /// </value>
        public float InitializationTime { get; private set; }

        /// <summary>
        /// Gets the current singleton instance of the component type, locating an existing instance in the scene or creating one if none is available.
        /// </summary>
        /// <value>
        /// The singleton component instance.
        /// </value>
        /// <remarks>
        /// If no instance has been assigned, the scene is searched for an existing component of the singleton type. When no existing component is found, a new hidden, non-saved GameObject is created and the component is added to it.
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
                        //We don't ever want this getting saved with the scene;
                        //we basically destroyed the one that was supposed to be in the scene and replaced it with this one 
                        go.hideFlags = HideFlags.HideAndDontSave;
                        instance = go.AddComponent<T>();
                    }
                }

                return instance;
            }
        }
        
        
        /// <summary>
        /// Initializes the persistent singleton instance when the component awakens during play mode. 
        /// Make sure to call base.Awake() in override if you need awake.
        /// </summary>
        /// <remarks>
        /// Records the initialization time, marks the GameObject to persist across scene loads,
        /// removes older instances of the same component type, and assigns the static instance
        /// reference if one has not already been set.  Overrides should call the base implementation
        /// to preserve singleton regulation behavior.
        /// </remarks>
        protected virtual void Awake()
        {
            if (!Application.isPlaying) return;

            InitializationTime = Time.time;
            DontDestroyOnLoad(gameObject);

#if UNITY_6_4_OR_NEWER
            // Use parameterless overload
            var oldInstances = FindObjectsByType<T>();
#else
            // Use old overload
            var oldInstances = FindObjectsByType<T>(FindObjectsSortMode.None);
#endif
            foreach (var old in oldInstances)
            {
                if (old.GetComponent<RegulatorSingleton<T>>().InitializationTime < InitializationTime)
                    Destroy(old.gameObject);
            }

            if (instance == null) instance = this as T;
        }
    }
}