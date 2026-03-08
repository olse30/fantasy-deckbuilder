# CLI Compilation Gate — Unity Verification Without MCP

**Applies to:** gsd-executor, gsd-debugger, any agent doing C# work when MCP is unavailable
**When:** After creating or modifying ANY `.cs` file, BEFORE committing

## Prerequisites

Unity must be installed. The CLI gate auto-detects the Unity executable from the project version:

```bash
# Auto-detect Unity path from project version
UNITY_VERSION=$(sed -n 's/^m_EditorVersion: //p' "Axe & Aether/ProjectSettings/ProjectVersion.txt")
UNITY_PATH="/c/Program Files/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity.exe"
PROJECT_PATH="Axe & Aether"
```

**Important:** If Unity is already open with this project, batch mode commands will fail with "already running." The pre-commit hook handles this automatically (skips batch tests, prints a reminder). For manual CLI usage, close Unity first or use the editor's Test Runner instead.

## The 4-Step CLI Gate

Every C# change must pass all four steps. Do NOT skip steps. Do NOT rely on `dotnet build` (it misses Unity-specific issues).

### Step 1: Compile and Generate .meta Files

Run Unity in batch mode. This opens the project, triggers domain reload (compilation + .meta generation), and exits:

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -logFile /tmp/unity-compile.log \
  -quit
```

This single command replaces both `execute_menu_item("File/Save Project")` and `manage_asset(action="import")` from the MCP gate — batch mode compilation handles .meta generation automatically.

### Step 2: Check for Compilation Errors

Parse the Unity log for compiler errors:

```bash
# Check for C# compiler errors
grep -E "^Compilation failed|error CS[0-9]+" /tmp/unity-compile.log

# Check for other Unity errors during import
grep -i "^error\b" /tmp/unity-compile.log | grep -v "^Error:" | head -20
```

**Zero tolerance for errors.** Fix every compiler error before proceeding.

For a quick summary of all issues:

```bash
# Count errors and warnings
echo "Errors:   $(grep -c 'error CS' /tmp/unity-compile.log 2>/dev/null || echo 0)"
echo "Warnings: $(grep -c 'warning CS' /tmp/unity-compile.log 2>/dev/null || echo 0)"
```

### Step 3: Run EditMode Tests

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -runTests -testPlatform EditMode \
  -testResults /tmp/test-results.xml \
  -logFile /tmp/unity-test.log \
  -quit
```

Check results:

```bash
# Quick pass/fail check from exit code
echo "Exit code: $?"  # 0 = all passed, non-zero = failures

# Parse XML results for details
grep -oP 'result="\K[^"]+' /tmp/test-results.xml | sort | uniq -c

# Show failed test names
grep 'result="Failed"' /tmp/test-results.xml | grep -oP 'name="\K[^"]+'
```

**All tests must pass.** Zero failures required before committing.

### Step 4: Stage .meta Files

After successful compilation, Unity has generated .meta files for all new/changed .cs files. Stage them alongside the source:

```bash
# Stage .cs files and their .meta counterparts
for cs in $(git diff --name-only -- '*.cs'); do
  git add "$cs"
  [ -f "${cs}.meta" ] && git add "${cs}.meta"
done

# Verify no .meta files are missing
git diff --cached --name-only -- '*.cs' | while read cs; do
  [ ! -f "${cs}.meta" ] && echo "MISSING: ${cs}.meta"
done
```

## Running PlayMode Tests (When Needed)

PlayMode tests require different flags — **no `-quit`**, **no `-nographics`**:

```bash
"$UNITY_PATH" -batchmode \
  -projectPath "$PROJECT_PATH" \
  -runTests -testPlatform PlayMode \
  -testResults /tmp/playmode-results.xml \
  -logFile /tmp/unity-playmode.log
```

Unity exits automatically when PlayMode tests complete.

## Scene Wiring and SO Creation via `-executeMethod`

For operations that require Unity's runtime (creating GameObjects, ScriptableObjects, wiring serialized references), use the `CliBatchHelper` editor script:

### Validate Scene Wiring

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AxeAndAether.Editor.CliBatchHelper.ValidateWiring \
  -logFile /tmp/unity-validate.log \
  -quit

# Check validation output
grep "\[CliBatchHelper\]" /tmp/unity-validate.log
```

### Create ScriptableObject Asset

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AxeAndAether.Editor.CliBatchHelper.CreateSO \
  --soType "AxeAndAether.Core.Combat.CombatTuningConfig" \
  --soPath "Assets/Config/CombatTuning.asset" \
  -logFile /tmp/unity-create-so.log \
  -quit
```

### Add Component to GameObject

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AxeAndAether.Editor.CliBatchHelper.AddComponent \
  --goName "RunDirector" \
  --componentType "AxeAndAether.Runtime.MyNewComponent" \
  -logFile /tmp/unity-add-component.log \
  -quit
```

### Execute a Setup File (Bulk Operations)

For multiple operations (create GOs, add components, create SOs, wire refs), write a JSON setup file and execute it in one batch:

```bash
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AxeAndAether.Editor.CliBatchHelper.ExecuteSetup \
  --setupFile "Assets/Editor/setup.json" \
  -logFile /tmp/unity-setup.log \
  -quit
```

See `CliBatchHelper.cs` for setup file format.

## Namespace Shadow Traps

Same as MCP gate — these WILL cause compile errors if used unqualified:

| Shadow | Shadows | Always Write |
|--------|---------|-------------|
| `AxeAndAether.Core.Math` | `System.Math` | `System.Math.Max(...)`, `System.Math.Abs(...)` |
| `AxeAndAether.Player.Debug` | `UnityEngine.Debug` | `UnityEngine.Debug.Log(...)` in `AxeAndAether.Player.*` |
| `AxeAndAether.Core.Grid.GridStateModel` | `AxeAndAether.World.GridState.GridStateModel` | Always fully qualify |

## Comparison: MCP Gate vs CLI Gate

| Operation | MCP Gate | CLI Gate |
|-----------|----------|----------|
| Save project | `execute_menu_item("File/Save Project")` | N/A (batch mode handles it) |
| Asset import / .meta gen | `manage_asset(action="import")` | Automatic during batch compile |
| Wait for compilation | Poll `editor_state.isCompiling` | Batch mode blocks until done |
| Check errors | `read_console(types=["error"])` | `grep 'error CS' compile.log` |
| Run tests | `run_tests(mode="EditMode")` | `-runTests -testPlatform EditMode` |
| Create GameObject | `manage_gameobject(action="create")` | `-executeMethod CliBatchHelper.AddComponent` |
| Create SO asset | `manage_scriptable_object(action="create")` | `-executeMethod CliBatchHelper.CreateSO` |
| Wire serialized ref | `manage_gameobject(set_component_property)` | `-executeMethod CliBatchHelper.ExecuteSetup` |
| Validate wiring | `manage_gameobject(action="find")` + `get_component` | `-executeMethod CliBatchHelper.ValidateWiring` |

## Executor Checklist Integration

When the gsd-executor builds its completion checklist in CLI mode, it MUST include:

```
- [ ] Unity CLI compilation gate passed for every commit containing `.cs` files
      (batch compile → 0 log errors → .meta files generated → EditMode tests pass → .meta files staged)
```

## Limitations vs MCP Mode

- **Slower feedback loop**: Each batch mode invocation opens and closes Unity (~15-30s startup).
- **No interactive scene inspection**: Cannot browse hierarchy or inspect components interactively. Use `ValidateWiring` for automated checks.
- **No screenshots**: Cannot capture game view screenshots for visual verification.
- **No real-time console**: Must parse log files instead of streaming console output.

When faster iteration is needed, switch back to MCP mode by opening Unity with MCP enabled.
