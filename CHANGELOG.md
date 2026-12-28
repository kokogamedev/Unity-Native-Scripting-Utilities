# Changelog

All notable changes to this project will be documented in this file.

The format adheres to [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/).

---

## [0.9.0] - 2026-04-09

### Added
- Moved native C#/Unity utilities from the original personal mega-package into their respective categories.
- Organized and documented features across `Core`, `Randomization`, `Collection`, `Animation`, `Math`, `Interpolation`, `Combinatorics`, `IO`, `Rendering`, and `Testing` utilities.
- Added README and feature summaries for each category.
- Wrote fresh examples in Documentation for major components.
- Package restructured to follow Unity's package format for project modularity.
> This marks the first formal release of the utilities—in use in other packages, but with planned improvements, testing, completions, and refinements in future updates.
---

### Todo
- Refactor **IO Utilities** and improve compatibility with Unity workflows.
- Expand **Rendering Utilities** for handling custom shader properties.
- Add more **Testing Utilities** to ensure runtime stability and provide better debugging tools.
- Test **Easing** functions to ensure they are ready for use.
- Add more examples and test scenes that demonstrate the various utilities while implementing custom testing solution.

---

## [0.9.1] - 2026-04-10

### Changed
- Introduced new `IHaveMutableID<T>` and `IHaveMutableGuid<T>` interfaces to supplant the old `IHaveID<T>` and `IHaveGuid<T>` interfaces in order to support immutable/mutable IDs. Created new `IHaveID<T>` and `IHaveGuid<T>` interfaces that simply store IDs and implement `IEquatable<T>` (the immutable ID versions), having their mutable counterparts implement them.
- Adjusted the `GenerateID` methods for `IHaveMutableID<T>` and `IHaveMutableGuid<T>` interfaces to return the IDs they generate (`int` and `Guid` types, respectively).
- Added an overload for `IHaveMutableID<T>.GenerateID` method that accepts no parameters in the event the string name had been previously cached in place of passing an unnecessary string and incurring a performance impact.

### Chores
- Small refactoring of the FNV1a hash function implementation in `ComputeFNV1aHash` extension method - no logic impact.

---

## [0.9.2] - 2026-04-10

### Added **New Feature:** Programming Patterns.
- Introduced new submodule to the Programming Patterns feature to facilitate the implementation of the **Flyweight Command Pattern** while making use of Unity's `ScriptableObject` system for serialization and inspector support.
- Introduced abstract base classes for reusable commands in `PsigenVision.Utilities.Patterns.Commands`.
    - **`CommandActionSO<On, With>`**: Operates on a target object with associated input data.
    - **`CommandActionSO<On>`**: Operates on a target object without additional data.
    - **`CommandActionMultiSO<On, With>`**: Operates on a target object with a dynamic array of inputs.

---
## [0.9.3] - 2026-04-18

### Added to **Core Utilities**
- Introduced `IsValidMemberName` for validating C# member names against naming conventions and reserved keywords.
- Added `StringExtensions.IsValidDotSeparatedPath` to validate dot-separated paths (e.g., namespaces). Ensures each segment abides by C# member naming conventions.
- Added `AppendDigitForUniqueName` to effortlessly generate unique names using customizable numeric suffixes.
- Introduced `LengthenBy` for dynamically resizing arrays while maintaining original data, with optional reversed placement.
- Added `IDataProvider<T>` interface for lightweight and type-safe structured data retrieval.

### Added to **Programming Patterns**
- Introduced new `ref` overloads into the following methods to enhance flexibility and enable in-place data modifications:
  - `CommandActionSO<On, With>`:
    - `Execute(On obj, ref With data)`
  - `CommandActionMultiSO<On, WithA, WithB>`:
    - `Execute(On obj, ref WithA dataA, WithB dataB)`
    - `Execute(On obj, WithA dataA, ref WithB dataB)`
    - `Execute(On obj, ref WithA dataA, ref WithB dataB)`

These additions extend the Flyweight Command Pattern's support for scenarios where commands need to directly modify the data passed to them or reduce overhead for copying large structs, offering greater versatility for developers.

### Added to and Refactored **IO Utilities**
- Addition of `EnsureDirectory` extension method with the same implementation as the `EnsureDirectoryExists` helper method.
- Small refactoring of a few methods (if inversion to reduce nesting).

---

## [0.9.4] - 2026-04-19

### This is an integration of the former Editor Scripting Utils Package's Basic Extensions into Unity Native C# Scripting Extensions

### New Additions
#### Added
- **EscapeSpecialChars/EscapeSpecial**: A string helper method/extension method pair useful for processing an input string such that it escapes special characters. 

### The Previous Package's ChangeLog has been pasted below

### 2026-04-07
#### Added
- **EditorExtensions**:
  - `SetBoxedValue`: Allows updates of nested `SerializedProperty` values using a dot-separated path.
  - `GetValue` & `SetValue`: Reflection-based methods for retrieving and assigning serialized property values.
  - `GetSystemType`: Provides the `System.Type` for serialized fields.
  - `GetFieldViaPath`: Accesses `FieldInfo` for a field based on the serialized property's path.
- **ReflectionExtensions**:
  - `SetValueViaPath`: Updates nested object fields using a string-based dot-separated path.
  - `GetFieldMapsViaPath`: Resolves object and type stacks, supporting indexed collections.
  - `GetFieldViaPath`: Retrieves `FieldInfo` for nested fields using reflection.
  - `TryParseCollectionPart`: Parses and resolves indexed collection paths (e.g., "list[3]").
  - `IListMemberPointer`: Introspects and modifies list or array items for reflection operations.
- **EnumExtensions**:
  - `TryGetEnumByIndex<T>`: Dynamically retrieves an enum value based on its index order.
  - `TryGetEnumByIndex`: Resolves enum values dynamically using the field name and its definition order.

#### Notes
- This package is designed to simplify Unity editor scripting workflows by providing robust reflection-based utilities.
- The **first release** offers foundational support for serialized property handling, advanced reflection techniques, and dynamic enum manipulation.
- The package includes documentation for all key features.


### 2026-04-09

#### Included failure handling in setting of boxed methods, and refactored reflection extension methods

#### Changed
- `GetBoxedValueViaPath` renamed to `TrySetBoxedValueViaPath`, made to return the success-boolean value returned by editor extension method `SetValueViaPath`, internally sets the property's boxed value to the modified boxed value in the event of success, and outputs the modified property in a new out parameter.
- Removed redundant `SetBoxedValue` accepting a path parameter as it now performs the same function as `TrySetBoxedValueViaPath`
- Changed `Try`

#### Refactored
- `TryGetEnumByIndex` extension method off of `object` now accepts as an optional parameter a `BindingFlag`, and is, by default, set to find all non-public and public instance fields.
- `SetValueViaPath` now renamed to `TrySetValueViaPath`, and was internally refactored without modification of logic (code cleanup).


### 2026-04-17

#### Fixed Issue with Collections not being Identified for Serialized Properties

#### Fixed
- `GetFieldViaPath` was failing due to a quirk in how Unity handles collections when they are derived from `SerializedProperty`, namely using the convention "collectionName.Array.data[index]" rather than "collectionName.data[index]". A fix was enacted to detect and strip away this pattern if encountered.
- Fixed reversed safety check in `TryParseCollectionAccess` in which failure occurred when a collection index was successfully parsed.

---
## [0.9.5] - 2026-05-17

### Added `Hasher` to **Core Utilities**
- Moved `StringExtensions.ComputeFNV1aHash` to new helper class `Hasher` and renamed to `HashFNV1a`.
- Introduced `IsValidMemberName` for validating C# member names against naming conventions and reserved keywords. 
- Added FNV-1a hash extensions methods for string and char types in overloads that return int or uint (`HashFNV1a` and `HashIntFNV1a`). 
- Added `HashMix` overloads that combine existing hash with another hash to form a sort of nested hash result via an algorithm in which each byte of the nested hash is processed individually to ensure a well-distributed result.

### Added `LifecycleTracker` to **Core Utilities**
- Added static helper class `LifecycleTracker` to centralize both editor and runtime/build lifecycle handling such as application quit (via applicationQuitting event) tied either to EditorApplication.quitting in the case of the Unity Editor or Application.quitting in the case of runtime/build.

### Added `SceneTracker` to **Core Utilities**
- Added static utility class `SceneTracker` for tracking the status of scenes in a Unity application (contained in build settings). It maintains scene status information, and it offers methods and events for querying and monitoring changes in scene states.

### Added `NativeSingelton` to **Programming Patterns**
- Added abstract base class `NativeSingleton` to provides a generic singleton implementation for pure C# types that require a single instance featuring lazy instantiation and automatic disposal on application quit (also supporting manual disposal).

---
## [0.9.7] - 2026-07-21

### Added new **User-Defined Types (UDT) Module** with Value Override UDTs
- Introduced new module to the Native Utilities package aimed at the introduction of various User-Defined Types (UDTs) whose use extends beyond any singular application requirement, offering a flexible and efficient way to handle complex data structures and types within Unity projects.
- Introduced new Value Override UDTs to UDT module. These UDTs are designed to encapsulate binary value functionality (default vs override value) of various types into a low-level data structure. 
- Introduced custom inspector (custom property drawer) for Value Override UDTs.

---
## [0.9.8] - 2026-07-23

### ValueOverrides UDT Update
- Encapsulated EntityIdOverride UDT and its related references (e.g. in property drawer) in `#if UNITY_6000_2_OR_NEWER` directive as the EntityId type is not available in Unity versions prior to 6.2.

### EditorExtensions Method: GetValueText
- Added `GetValueText` method to `SerializedProperty` extension class. This method extracts and returns the text-version of the value retained within the serialized property.

### Documentation
- Corrected some documentation errors.
- Adjusted the README to incorporate optional scoped registry installation instructions.

---

## [0.9.9] - 2026-07-24

### Fixes: Improper Handling of Character and Generic SerializedProperty Types in Editor Utitilies
- All methods that set/get/convert a serialized property based on its contained type (`GetBoxedValue`, `SetBoxedValue`, `TrySetBoxedValueViaPath`, `GetValueText`) in the case that it is of type `SerializedPropertyType.Character` incorrectly attempted to extract `stringValue` from the value's SerializedProperty. Apparently, this is not supported in Unity, and the value had to be extracted from `boxedValue`.
- All methods that set/get/convert a serialized property based on its contained type (`GetBoxedValue`, `SetBoxedValue`, `TrySetBoxedValueViaPath`, `GetValueText`) in the case that it is of type `SerializedPropertyType.Generic` incorrectly attempted to extract `objectReferenceValue` from the value's SerializedProperty. These represent pure C# types (non-UnityEngine.Object) and therefore we must extract `boxedValue` instead.

### New Editor Script Utils Class: StructGUI
- Introduced a new class `StructGUI` within the `EditorExtensions` namespace. This class provides methods for updating and retrieving values from serialized properties that specifically represent structs using tried and tested practices to handle value semantics. Methods within this class utilize a combination of reflection and native UnityEditor practices under the hood to overcome modification-persistence issues inherent to editor scripting with structs. 
- Introduced `TryApplyModifiedProperty` to `StructGUI` class. This method attempts to apply modifications to the field of a struct to both that field and the struct instance to which it belongs via the field's modified SerializedProperty.
- Introduced `TryPropertyField` to `StructGUI` class. This method attempts to draw a struct's field as a property field and sync the changes to the outer struct property.

### Fix Value Override UDT Property Drawer
- Fixed the Value Override UDT Property Drawer to properly exit resettingDefault mode when the user presses any of the "escape" keys (Escape, Enter, Return) rather than automatically when a modification is made.
- Fixed TryUpdateValue method which incorrectly used the inner property's type rather than the outer property's type as the key for locating the necessary field path in the internally maintained dictionary.

---

## [0.9.10] - 2026-08-07

### Addition: Editor Scripting Utilities - StructGUI
- Introduced `string PrependArrayAccessPath(string fieldAccessPath, SerializedProperty previousOuterProperty, out SerializedProperty newOuterProperty)` method. This method prepends the provided dot-separated access path with the encapsulating collection index-access portion using the serialized property for that array (e.g. "leftWheel.hasVisual" becomes "axles[1].leftWheel.hasVisual") and also outputs the SerializedProperty of the array instance's encapsulator.

### Changes: Editor Scripting Utilities - Reflection Utilities
#### Changed: `GetFieldViaPath` Method
- Introduce special handling for property-access rather than field-access in the dot-separated path.
- Added optional `flags` parameter to specify binding flags used to search for the field - otherwise assumed to be public, non-public, and instance.

#### Changed: `IListMemberPointer`struct
- Introduced an additional object member `Encapsulator` which contains a reference to the object encapsulating the collection.
- Modified constructor to receive the collection's encapsulator object rather than the collection object itself. The initialization of the `Container` member is done within the constructor, and double-checked in the `GetValue` and `SetValue` methods whenever called.
- Changed name to `ListMemberPointer` to remove left-over interface naming.

### Fixes: Editor Scripting Utilities

#### Fixes: StructGUI
**Methods Changed**: `public static bool TryApplyModifiedProperty(SerializedProperty fieldProp, string fieldName, SerializedProperty outerStructProperty)`
- Due to the way property drawers handle arrays (the property passed in is an element access to the array rather than the instance contained within it), that special case was addressed by rolling back the field-access path to include the array access segment, and the outer property rolled back to the object containing that array (e.g. "leftWheel.hasVisual" becomes "axles[1].leftWheel.hasVisual" and the outer serialized property is now for the WheelHub instance containing that axles array).


#### Fixes: ReflectionExtensions
**Methods Fixed**:
1. `public static bool GetFieldMapsViaPath(...)`
2. `public static bool TrySetValueViaPath(this object target, System.Type type, string path, object value)`

**Classes/Structs Fixed**:
1. `IListMemberPointer`

##### Fixed: `IListMemberPointer`

- Fixed incorrect usage of the `Container` object member, which assumed it could both be used to retrieve/set a value from that collection as well as cache a reference to the collection. The former role belongs to the collection's encapsulator, now cached in the `Encapsulator` member.
- Fixed `GetValue`, `SetValue`, and `OverrideArrayIndex' to retrieve the value of the collection from the `Encapsulator` rather than the `Container`.

##### Fixed: `GetFieldMapsViaPath`
- Fixed incorrect exit case for collection handling in which an `IList` implementation is used as a condition for an array.
- Fixed incorrect initialization of collection object via wrapping in a `ListMemberPointer` instance such that it passes in the collection's encapsulator rather than the collection itself.

##### Fixed: `TrySetValueViaPath`
- Fixed incorrect use of reflection to retrieve a field from the containing object in which the object of the field itself was passed in rather than its encapsulator.
- Accounted for unhandled case in which the root field in the dot-separated path was a collection.

---
## [0.9.11] - 2026-08-28

### **Massive Package Migration: PsigenVision Core C# Utilities**
- Migrated the most foundational portions of this package into a new dependency package, `com.psigenvision.utilities.core` in order to (1) debloat this package, and (2) allow for more granular depenency chains for other packages to reduce dependency-bloat.

#### **Migration Manifest**
The following feature sets have been migrated to `com.psigenvision.utilities.core`:
1. Core Utilities - _renamed to "Common Utilities"_
2. Combinatorics Utilities
3. Editor Utilities
4. IO Utilities
5. Randomization Utilities
6. Testing Utilities

---

## [0.9.12] - 2026-08-28

### ValueOverride UDT Added Method
- Added `EitherOr` method to all ValueOverride UDTs which returns either the override value or the default value based on a random condition.

---

## [0.9.13] - 2026-12-07

### Added
- `Interpolate` static class with frame-independent exponential decay smoothing methods:
  - `Decay(float/Vector3)` — applies exponential decay toward a target using a direct decay rate (1–25, slow to fast)
  - `DecayOverDuration(float/Vector3)` — derives the decay rate from a desired completion duration and an `epsilon` convergence threshold (default 99%)
  - `IsComplete(float)` — returns `true` when the current value has reached within `epsilon` of the target

---



### Fixed: AnimationCurveHelper.InvertCurve uses Editor-Only Code (the AnimationUtility class) and must be wrapped in #if UNITY_EDITOR

---

## [0.9.15] - 2026-12-08

### Fixed
- Runtime build failures caused by AnimationCurve inversion relying on UnityEditor.AnimationUtility.
- DeriveSyncedAnimatedFloat and AnimatedPropertyData now use a runtime-safe curve inverter.
- Editor-only curve inversion moved to AnimationCurveUtility.

### Added
- RuntimeCurveUtility: provides build-safe inverse curve generation without tangent manipulation.
- Documentation for Editor vs Runtime curve inversion behavior.

### Changed
- AnimatedPropertyData now conditionally selects the correct inversion method using UNITY_EDITOR.
- AnimationCurveHelper replaced by AnimationCurveUtility (Editor) and RuntimeCurveUtility (Runtime).
- 
---
## [0.9.16] - 2026-12-22

### Added

#### Singleton Module
- Introduced new **Singleton Module** (`PsigenVision.Utilities.Singleton` namespace) consolidating all singleton base classes under a single module:
  - **`Singleton<T>`** — scene-local MonoBehaviour singleton. Lazily resolves via cache → `FindAnyObjectByType<T>` → auto-generated GameObject. Last `Awake` wins; no cross-scene persistence.
  - **`PersistentSingleton<T>`** — first-instance-wins MonoBehaviour singleton with `DontDestroyOnLoad`. Subsequent duplicates self-destroy on `Awake`. Includes `AutoUnparentOnAwake` (default `true`) to detach from hierarchy before persistence.
  - **`RegulatorSingleton<T>`** — newest-instance-wins MonoBehaviour singleton. Each instance records `InitializationTime` and destroys older duplicates on `Awake`. Auto-generated GameObjects use `HideFlags.HideAndDontSave`.
  - `NativeSingleton<T>` moved here from the Programming Patterns module (no behavior change).
- Added `TryGetInstance()` to `RegulatorSingleton<T>` for consistency with the other singleton classes.

#### Command Pattern Module
- Extracted **Command Pattern** from the Programming Patterns module into its own standalone module. No code changes — `CommandBaseSOs.cs` is unchanged; this is a structural/documentation reorganization.

### Changed
- Unified all singleton classes to the `PsigenVision.Utilities.Singleton` namespace (singular). Previously `Singleton<T>` and `PersistentSingleton<T>` used `PsigenVision.Utilities.Singletons` (plural).
- Programming Patterns module dissolved in favor of explicit per-pattern modules (`Singleton Module`, `Command Pattern`). The former `Programming Patterns.md` now redirects to the new module docs.

### Fixed
- **`NativeSingleton<T>.Dispose()`**: `hasInstance` was not reset to `false` after dispose. `HasInstance` returned `true` and `Instance` returned `null` instead of recreating. Now correctly resets `hasInstance = false`.
- **`PersistentSingleton<T>.Awake()`**: If `Instance` was accessed before `Awake` fired, `FindAnyObjectByType<T>` would assign the scene object to `instance`. When that object's own `Awake` then ran, the `instance != null` check caused it to destroy itself — the only valid instance. Guard condition updated to `instance == null || instance == this as T`.
- **`NativeSingleton<T>.Instance`**: Removed inaccurate "Thread-safe" XML doc comment. The property is not synchronized and concurrent access requires external locking.
---