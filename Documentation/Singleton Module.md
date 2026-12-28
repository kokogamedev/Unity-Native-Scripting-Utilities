# Singleton Module

The **Singleton Module** provides four singleton base classes covering the most common Unity singleton scenarios: pure C# singletons, scene-local MonoBehaviour singletons, cross-scene persistent singletons, and persistent singletons where the newest instance wins.

---

## Overview

| Class | Persists Across Scenes | Duplicate Handling | Instance Survival |
|---|---|---|---|
| `Singleton<T>` | No | Last Awake wins | N/A |
| `PersistentSingleton<T>` | Yes | Later duplicates self-destroy | First-wins |
| `RegulatorSingleton<T>` | Yes | Older instances destroyed | Newest-wins |
| `NativeSingleton<T>` | N/A (pure C#) | Only one ever created | Singleton pattern |

> **Namespace:** All four classes are in `PsigenVision.Utilities.Singleton`.

---

## `PsigenVision.Utilities.Singleton` Namespace

### Classes:
- **`Singleton<T>`**
- **`PersistentSingleton<T>`**

---

### `Singleton<T>`

#### Overview
**`Singleton<T>`** is a MonoBehaviour base class providing a lazily resolved singleton instance for the given component type. When `Instance` is accessed, it checks the cached reference first, then searches the active scene with `FindAnyObjectByType<T>`, and finally creates a new auto-generated GameObject if none is found.

The instance is **not** marked to persist across scene loads — it is scene-local by default.

#### Members
- **Properties**:
    - `static T Instance`: Gets the singleton instance, creating it if necessary. The auto-generated GameObject is named `typeof(T).Name + " Auto-Generated"`.
    - `static bool HasInstance`: Returns `true` if an instance is currently assigned (reference is non-null).
- **Methods**:
    - `static T TryGetInstance()`: Returns the current instance if one exists, or `null` if not. Use this to check presence without triggering creation.

#### Example Usage
```c#
public class GameManager : Singleton<GameManager>
{
    public int Score { get; private set; }

    public void AddScore(int amount) => Score += amount;
}

// From anywhere:
GameManager.Instance.AddScore(10);

// Safe check without triggering lazy creation:
if (GameManager.HasInstance)
    GameManager.Instance.AddScore(5);
```

#### Notes
- The instance does not survive scene loads. For cross-scene persistence, use `PersistentSingleton<T>` or `RegulatorSingleton<T>`.
- If multiple instances exist simultaneously, the last one to call `Awake` will be the active singleton reference. No duplicates are automatically destroyed.
- Override `Awake` in derived classes to add initialization, but call `base.Awake()` (or manually assign `instance = this as T`) to maintain the singleton reference.

---

### `PersistentSingleton<T>`

#### Overview
**`PersistentSingleton<T>`** extends the basic singleton pattern with cross-scene persistence. The first instance to `Awake` is kept and marked with `DontDestroyOnLoad`. Any subsequent instances that awake while one already exists are immediately destroyed.

#### Members
- **Properties**:
    - `static T Instance`: Gets the singleton instance, creating it if necessary.
    - `static bool HasInstance`: Returns `true` if an instance is currently assigned.
    - `bool AutoUnparentOnAwake`: When `true` (default), the GameObject detaches from its parent before `DontDestroyOnLoad` is called. Required if the singleton is not at the scene root, since `DontDestroyOnLoad` only works on root-level GameObjects.
- **Methods**:
    - `static T TryGetInstance()`: Returns the current instance without triggering creation.

#### Example Usage
```c#
public class AudioService : PersistentSingleton<AudioService>
{
    public void PlaySFX(AudioClip clip) { /* ... */ }
}

// Works across all scenes — only one instance ever exists:
AudioService.Instance.PlaySFX(clip);
```

#### Notes
- **First-instance-wins:** The first `Awake` call wins. Subsequent duplicates are `Destroy`-ed (deferred to end of frame, not immediate).
- If the singleton is nested in the scene hierarchy, leave `AutoUnparentOnAwake` enabled. Disabling it while keeping a parent will silently fail to persist across loads.
- For use cases where a reloaded or late-spawned instance should take priority over the existing one, use `RegulatorSingleton<T>` instead.

---

### Classes (continued):
- **`NativeSingleton<T>`**
- **`RegulatorSingleton<T>`**

---

### `NativeSingleton<T>`

#### Overview
**`NativeSingleton<T>`** provides a singleton pattern for **pure C# classes** (non-MonoBehaviour). The instance is lazily created on first access using `T`'s parameterless constructor. On creation, it subscribes to `LifecycleTracker.applicationQuitting` for automatic cleanup. If `T` implements `IDisposable`, its `Dispose()` method is called on quit.

#### Members
- **Properties**:
    - `static T Instance`: Gets the singleton instance, creating it if it does not yet exist.
    - `static bool HasInstance`: Returns `true` if the instance has been created. Does not trigger creation.
- **Methods**:
    - `static void Dispose()`: Unregisters from `LifecycleTracker`, calls `IDisposable.Dispose()` on the instance if applicable, and nulls the reference. `Instance` will lazily create a fresh instance on next access.

#### Example Usage
```c#
public class SaveSystem : NativeSingleton<SaveSystem>, IDisposable
{
    private StreamWriter _writer;

    public SaveSystem()
    {
        _writer = new StreamWriter("save.dat");
    }

    public void Save(string data) => _writer.WriteLine(data);

    public void Dispose()
    {
        _writer?.Close();
        _writer = null;
    }
}

// From anywhere:
SaveSystem.Instance.Save("player_data");

// Check without triggering creation:
if (SaveSystem.HasInstance)
    SaveSystem.Instance.Save("checkpoint");
```

#### Notes
- `T` must be a `class` with a **parameterless constructor** (`where T : class, new()`).
- Not intended for `MonoBehaviour` types — use `Singleton<T>`, `PersistentSingleton<T>`, or `RegulatorSingleton<T>` for Unity components.
- Thread safety is not guaranteed. If `Instance` may be accessed from multiple threads simultaneously, add external synchronization.

---

### `RegulatorSingleton<T>`

#### Overview
**`RegulatorSingleton<T>`** is a persistent MonoBehaviour singleton where the **newest instance wins**. Each instance records its `InitializationTime` on `Awake`, then destroys all existing instances of the same type that were initialized earlier. This is the inverse of `PersistentSingleton<T>` and is useful when a reloaded or re-entered scene should replace the existing singleton with a fresh one.

The auto-generated fallback GameObject uses `HideFlags.HideAndDontSave` to prevent it from being saved with the scene.

#### Members
- **Properties**:
    - `static T Instance`: Gets the singleton instance, creating it if necessary. Fallback auto-generated GameObjects are hidden and not saved to the scene.
    - `static bool HasInstance`: Returns `true` if an instance is currently assigned.
    - `float InitializationTime`: The value of `Time.time` recorded when this instance's `Awake` ran. Used to compare creation order and determine which duplicates to destroy.
- **Methods**:
    - `static T TryGetInstance()`: Returns the current instance without triggering creation.

#### Example Usage
```c#
public class LevelManager : RegulatorSingleton<LevelManager>
{
    protected override void Awake()
    {
        base.Awake(); // Required — drives the duplicate regulation logic
        // Additional initialization here
    }

    public void LoadNextLevel() { /* ... */ }
}
```

#### Notes
- **Newest-instance-wins:** Any instance initialized earlier than the current one is destroyed. Re-entering a scene with a new `LevelManager` will replace the previous one.
- Derived classes **must call `base.Awake()`** if they override `Awake`. Skipping this will break the duplicate regulation entirely.
- Unlike `PersistentSingleton<T>`, there is no `AutoUnparentOnAwake` field — ensure the GameObject is already at the root or handle parenting manually before `base.Awake()` runs.

---
