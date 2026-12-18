# Plan: variables and conditions

Status: draft, not implemented.

## Goal

Replace the single `Interest` number with a system that covers the technical spec: name, faculty, outfit, points for four love interests, story flags, conditions, and saving.

## Design

### Definitions (model)

`VariableModel : ScriptableObject` describes one variable and is never changed during play.

| Field | Purpose |
| --- | --- |
| `id` | Stable key used in save files, such as `timur_points` |
| `defaultValue` | Value on New Game |
| `optionNames` | Optional labels, such as AUCA / MED / LINGUISTICS for `faculty` |

Every variable is an `int`: points are numbers, flags are 0 or 1, faculty and route are option indexes. The player name is the only text and is stored on its own.

### Runtime state

`GameState` is a plain C# class holding the values, the player name and the current node id. A controller owns it. Other code reads it; only that controller changes it.

This fills the empty "Runtime state" rule in `CLAUDE.md`. It saves to JSON directly, can be tested without a scene, and leaves assets untouched during play.

### Conditions and effects

Both are small serializable structs edited in the Inspector:

- `Condition`: variable, comparison (`==`, `!=`, `>=`, `<`), value. A list means all must be true.
- `Effect`: variable, operation (set, add), value.

### Story nodes

| Node | Change |
| --- | --- |
| Speech | Gains a list of effects (for example `met_timur = 1`) |
| Choice | Three fixed fields become a list of: text, show-if conditions, effects, target |
| Gate | Becomes a condition branch: ordered cases of conditions and target, plus a fallback |
| Chapter | No change in behaviour |

Each node type answers "what comes next, given this state". The controller stops checking node types and follows references directly, which removes the search through five hardcoded folder names.

### Player name

Text uses a `{name}` token, replaced before it reaches the view.

**Writing rule:** use `{name}` only where the name stays in the nominative. A custom name cannot be declined reliably, and the current story already contains "Айку" and "Айки". Those lines need rewording.

## Phases

Each phase leaves the game playable and can be its own pull request.

| # | Work | Done when |
| --- | --- | --- |
| 1 | Assembly definitions, `VariableModel`, `GameState`, conditions, effects, edit-mode tests | Tests pass, game unchanged |
| 2 | New choice and branch data, migration, controller and graph editor updates | Current story plays as before, using `timur_points` |
| 3 | `{name}` token and story text update | A custom name appears in dialogue |
| 4 | Node ids, save and load, Continue button | Quitting and continuing restores the place and values |
| 5 | Start screen: name, faculty, outfit | New Game collects all three |

After that the work is mostly writing: faculty prologues, meeting scenes for Emir, Eldar and Aktan, and endings.

## Migration (phase 2)

- Affects the question assets and the two gates.
- Keep the old fields until a temporary script in `Assets/Editor/TemporaryGeneratedScripts` has copied them into the new ones, then delete the script and the old fields.
- Work on a clean commit so the result can be reviewed and reverted.

## Risks

- **Editor work:** phases 4 and 5 need new UI. `CLAUDE.md` requires MCP for this, and no Unity MCP server is connected.
- **Assembly definitions:** tests need them, and the game assembly must then reference Spine, Input System and uGUI explicitly.
- **Save compatibility:** once players have saves, variable ids and node ids must not change.

## Open questions

1. **Route locking:** does the player pick a route from those with enough points (assumed here), or does the highest score win automatically?
2. **Outfits:** should the current separate hair and body switching become 3–5 ready-made looks, as the spec asks?
3. **Choice count:** is three buttons enough, or should some scenes offer four?
