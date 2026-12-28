# Command Pattern

The **Command Pattern** module provides reusable base abstractions for the **Flyweight Command Pattern** using Unity's `ScriptableObject`. Commands are stateless, serialized, and fully decoupled from the objects or logic they act upon — making them safe to reference from the Inspector, combine with UnityEvents, or dispatch through event systems.

---

## Namespace
```c#
PsigenVision.Utilities.Patterns.Command
```

---

## Class Summary
- **`CommandActionSO<On>`** — target only, no data.
- **`CommandActionSO<On, With>`** — target + one data argument, with a `ref` overload for value-type mutation.
- **`CommandActionMultiSO<On, WithA, WithB>`** — target + two data arguments, with all four `ref` combinations.
- **`CommandActionParamsSO<On, With>`** — target + variadic `params` array of data.

---

## Classes

### `CommandActionSO<On, With>`

#### Overview
Base abstraction for commands that operate on a target object (`On`) with associated input data (`With`). The `ref` overload allows the command to mutate value-type data in-place during execution.

#### Methods

##### `Execute(On obj, With data)`
```c#
public abstract void Execute(On obj, With data);
```

- **Description**: Executes the command on the target with the provided data.
- **Parameters**:
  - `On obj`: The object to operate upon.
  - `With data`: The data required for execution.

---

##### `Execute(On obj, ref With data)`
```c#
public abstract void Execute(On obj, ref With data);
```

- **Description**: Executes the command with the data passed by reference, allowing in-place modification of value types.
- **Parameters**:
  - `On obj`: The object to operate upon.
  - `ref With data`: The data to use and/or mutate during execution.

- **Usage Example**:
  ```c#
  [CreateAssetMenu(menuName = "Commands/ModifyStats")]
  public class ModifyStatsCommandSO : CommandActionSO<Player, float>
  {
      public override void Execute(Player player, ref float healthMultiplier)
      {
          player.Health *= healthMultiplier;
          healthMultiplier -= 0.1f;
      }
  }
  ```

---

### `CommandActionSO<On>`

#### Overview
Abstraction for commands that require only a target object to execute — no associated data.

#### Methods

##### `Execute(On obj)`
```c#
public abstract void Execute(On obj);
```

- **Description**: Executes the command on the specified target.
- **Parameters**:
  - `On obj`: The object to operate upon.

- **Usage Example**:
  ```c#
  [CreateAssetMenu(menuName = "Commands/DisableGameObject")]
  public class DisableGameObjectCommandSO : CommandActionSO<GameObject>
  {
      public override void Execute(GameObject obj)
      {
          obj.SetActive(false);
      }
  }
  ```

---

### `CommandActionMultiSO<On, WithA, WithB>`

#### Overview
Abstraction for commands that operate on a target with **two data inputs of potentially different types**. All four `ref` permutations are provided to give full flexibility over which arguments may be mutated during execution.

#### Methods

##### `Execute(On obj, WithA dataA, WithB dataB)`
```c#
public abstract void Execute(On obj, WithA dataA, WithB dataB);
```
- **Description**: Executes with both data arguments passed by value.

---

##### `Execute(On obj, ref WithA dataA, WithB dataB)`
```c#
public abstract void Execute(On obj, ref WithA dataA, WithB dataB);
```
- **Description**: `dataA` is by reference and may be mutated; `dataB` is by value.

---

##### `Execute(On obj, WithA dataA, ref WithB dataB)`
```c#
public abstract void Execute(On obj, WithA dataA, ref WithB dataB);
```
- **Description**: `dataB` is by reference and may be mutated; `dataA` is by value.

---

##### `Execute(On obj, ref WithA dataA, ref WithB dataB)`
```c#
public abstract void Execute(On obj, ref WithA dataA, ref WithB dataB);
```
- **Description**: Both data arguments are by reference and may be mutated.

- **Usage Example**:
  ```c#
  [CreateAssetMenu(menuName = "Commands/AdjustStats")]
  public class AdjustStatsCommandSO : CommandActionMultiSO<Player, float, float>
  {
      public override void Execute(Player player, ref float healthMultiplier, ref float staminaMultiplier)
      {
          player.Health *= healthMultiplier;
          player.Stamina *= staminaMultiplier;
          healthMultiplier -= 0.1f;
          staminaMultiplier -= 0.2f;
      }
  }
  ```

---

### `CommandActionParamsSO<On, With>`

#### Overview
Abstraction for commands that operate on a target with a **variadic array of data**. Useful for commands that apply a sequence or batch of homogeneous inputs.

#### Methods

##### `Execute(On obj, params With[] data)`
```c#
public abstract void Execute(On obj, params With[] data);
```

- **Description**: Executes the command with a variable number of data arguments.
- **Parameters**:
  - `On obj`: The object to operate upon.
  - `params With[] data`: A dynamic array of data.

- **Usage Example**:
  ```c#
  [CreateAssetMenu(menuName = "Commands/Rigidbody/AddImpulses")]
  public class AddImpulsesCommandSO : CommandActionParamsSO<Rigidbody, Vector3>
  {
      public override void Execute(Rigidbody rb, params Vector3[] forces)
      {
          foreach (var force in forces)
              rb.AddForce(force, ForceMode.Impulse);
      }
  }
  ```

---

## Usage Notes
1. Combine commands with UnityEvents, custom scriptable architectures, or event systems for clean, modular designs.
2. Organize concrete implementations in well-defined folders by purpose (e.g., `Movement`, `Interaction`, `Lifecycle`).
3. The `ref` overloads are most useful when `With` is a value type (struct). For reference types, the by-value and by-ref overloads are functionally equivalent.

---
