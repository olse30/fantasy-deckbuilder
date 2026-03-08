# Compilation Gate — Mandatory Unity Verification

**Applies to:** gsd-executor, gsd-debugger
**When:** After creating or modifying ANY `.cs` file, BEFORE committing

## The 4-Step Gate

Every C# change must pass all four steps in order. Do NOT skip steps. Do NOT rely on `dotnet build` (it misses Unity-specific issues: assembly references, namespace collisions, missing meta files).

### Step 1: Save Scene and Project

```
execute_menu_item("File/Save Project")
```

Do this FIRST, before any import/refresh/test. This prevents Unity modal "Save Scene" and "Reload Scene" popups that block MCP automation.

If play mode is active, exit it first:
```
manage_editor(action="stop")
```

### Step 2: Refresh Assets

```
manage_asset(action="import")  # on each changed .cs file
```

This triggers Unity to generate/update `.meta` files and start domain reload.

### Step 3: Wait for Recompilation

Check `editor_state` resource's `isCompiling` field, or sleep briefly until domain reload finishes. Do not proceed while compiling.

### Step 4: Check Console

```
read_console(types=["error","warning"])
```

- **Errors:** Fix every error before committing. Zero tolerance.
- **Warnings:** Evaluate each warning. Fix if it indicates a real problem.

## Pre-Test Gate

Before running ANY tests: always save scene and project first (`execute_menu_item("File/Save Project")`).

Tests that load scenes (e.g., `QuickSmokeTests`) will trigger "Save modified scene?" popups if the current scene has unsaved changes, blocking the test runner indefinitely.

## Meta File Enforcement

A pre-commit hook (`.githooks/pre-commit`) rejects any commit that stages `.cs` files without their corresponding `.meta` files.

When staging C# files, always stage the `.meta` alongside:
```
git add path/to/Script.cs path/to/Script.cs.meta
```

## Namespace Shadow Traps

These WILL cause compile errors if used unqualified. Memorize these before writing any C# code:

| Shadow | Shadows | Always Write |
|--------|---------|-------------|
| `AxeAndAether.Core.Math` | `System.Math` | `System.Math.Max(...)`, `System.Math.Abs(...)` |
| `AxeAndAether.Player.Debug` | `UnityEngine.Debug` | `UnityEngine.Debug.Log(...)` in `AxeAndAether.Player.*` |
| `AxeAndAether.Core.Grid.GridStateModel` | `AxeAndAether.World.GridState.GridStateModel` | Always fully qualify |

## Scene Wiring Gate

After creating ANY new MonoBehaviour or ScriptableObject config, also complete these before committing:

### New MonoBehaviours:
1. **Add to scene** — `manage_gameobject` to create GO or add component to existing
2. **Wire serialized references** — Set all `[SerializeField]` fields on the new component AND on existing components that reference it (RunDirector, SessionManager, etc.)
3. **Verify** — `manage_gameobject(action="find")` + `get_component` to confirm component exists and refs are non-null

### New ScriptableObject Configs:
1. **Create default asset** — `manage_scriptable_object(action="create")` immediately, not deferred
2. **Set defaults** — `manage_scriptable_object(action="modify")` with sensible values for all serialized fields
3. **Wire into consumers** — Assign the asset to every `[SerializeField]` that references it

## Executor Checklist Integration

When the gsd-executor builds its completion checklist, it MUST include:

```
- [ ] Unity compilation gate passed for every commit containing `.cs` files
      (asset refresh → recompile → 0 console errors → 0 project warnings → .meta files staged → no namespace shadow issues)
```

This checklist item is mandatory for any plan that touches C# code. If Unity MCP is unavailable (editor not running), STOP and return a checkpoint — do not commit C# changes without compilation verification.
