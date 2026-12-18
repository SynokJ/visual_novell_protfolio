# Project rules

Visual novel built with Unity 6000.6.6f1, URP 2D, uGUI and Spine. The new Input System is the only active input backend.

## Workflow rules

- Any temporary editor scripts (ex: building gameobject structures) should be placed in Editor/TemporaryGeneratedScripts and then deleted as your last step
- Avoid using GetComponents or GetChild use references to SerializedFields instead
- Use MCP to create or modify gameobject/prefabs, never edit YAML directly. Only if there are a large volume of changes create a temporary editor script
- Don’t ask the user to manually setup things in the editor, just do it with MCP
- If you are null checking and the result of failure is a bad outcome do a Debug.LogError so it doesn’t fail silently
- Events use `= delegate { }` initialization to avoid null checks
- Say done as the last thing when completing a long process
- Never suppress warnings using #pragma warning disable CS0414 fix instead

## Architecture: MVC

| Layer | What it is | Does | Does not |
| --- | --- | --- | --- |
| Model | `ScriptableObject` | Holds data | Touch scene objects, render, read input |
| View | Component | Renders text, images, effects and animation | Read input, decide what happens next |
| Controller | Component | Connects other components, reads input, manages flow | Render directly |

- Controllers raise events; views subscribe in `OnEnable` and unsubscribe in `OnDisable`.
- Views expose intent-named methods (`ShowLine`, `ShowChoices`) instead of exposing their UI components.

### Runtime state

Live values (variables, player name, current node) sit in the plain C# class `GameState`, owned by one controller. Only that controller changes it; other code reads it through `IReadOnlyGameState`. `VariableModel` assets only describe variables and never change during play.

## SOLID

Based on https://github.com/sercanevyapan/Unity-SOLID, adapted to this project. Where its examples use `GetComponent` or `FindObjectOfType`, the workflow rules above win.

- **Single responsibility:** one reason to change per component. Split input, logic, audio and visuals (reference: `ShipInput`, `ShipEngine`, `ShipHealth`).
- **Open/closed:** add behaviour with a new class, not a new `if`/`switch` branch. A new story node type should not require editing `NovelController`.
- **Liskov substitution:** a subclass must honour the base contract. No empty overrides and no overrides that silently change the meaning of a method.
- **Interface segregation:** small interfaces named after one capability. Do not force a class to implement members it does not use.
- **Dependency inversion:** high-level code depends on interfaces or abstract models, with the concrete one assigned through a serialized reference.

## Code conventions

- `[SerializeField] protected` field with a public read-only property.
- Abstract base classes are prefixed `Abstract`; model classes end in `Model`.
- Data assets live in `Assets/Resources/SOs/<Category>/`, with create menus under `SOs/...`.
