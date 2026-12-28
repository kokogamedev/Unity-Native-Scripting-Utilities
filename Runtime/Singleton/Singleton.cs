using UnityEngine;

namespace PsigenVision.Utilities.Singleton
{
    /// <summary>
    /// Provides a generic Unity singleton base for a component type.
    /// </summary>
    /// <typeparam name="T">
    /// The component type managed as a singleton instance.
    /// </typeparam>
    /// <remarks>
    /// The singleton instance is resolved lazily from the active scene when first requested.
    /// If no existing component of the requested type is found, a new GameObject is created
    /// and the component is added automatically. During play mode, the instance reference is
    /// assigned from Awake.
    /// </remarks>
    public class Singleton<T>: MonoBehaviour where T : Component
    {
        /// <summary>
        /// Stores the cached singleton instance of the component type.
        /// </summary>
        /// <remarks>
        /// This field is assigned during initialization or resolved lazily by the singleton accessors.
        /// </remarks>
        protected static T instance;

        /// <summary>
        /// Gets a value indicating whether the singleton instance has already been assigned.
        /// </summary>
        /// <value>
        /// <see langword="true"/> if an instance currently exists; otherwise, <see langword="false"/>.
        /// </value>
        public static bool HasInstance => instance != null;

        /// <summary>
        /// Gets the current singleton instance without creating or searching for one.
        /// </summary>
        /// <return>
        /// The existing singleton instance if one has been assigned; otherwise, null.
        /// </return>
        public static T TryGetInstance() => HasInstance ? instance : null;

        /// <summary>
        /// Gets the singleton instance of the component type.
        /// </summary>
        /// <value>
        /// The cached instance if available; otherwise, an existing instance found in the scene, or a newly created instance attached to an auto-generated GameObject.
        /// </value>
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
        /// Initializes the singleton reference for this component when the application is running.
        /// </summary>
        protected virtual void Awake()
        {
            if (!Application.isPlaying) return;

            instance = this as T;
        }
    }
}