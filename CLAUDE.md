# Claude Code Instructions — Wildcard Forest

## Language
All **text in issues, agent outputs, and specification documents is written in English**.
- Exception: code, API names, file names, technical identifiers.

## Source Of Truth
- `docs/first-thoughts.md` is the original game concept.
- `.planning/PROJECT.md` is the **single source of truth** for requirements and roadmap.
- If something is in the concept, do not "design it away".
- If something is missing from the concept: **add minimally**, no feature expansion.

## Hard Project Constraints (non-negotiable)
- **Fantasy deckbuilder** with auto-marching hero on a procedural forest grid.
- **No offline progress**, **no meta progress**, **no monetization**.
- Camera: **top-down**, tuned for grid readability.
- World logic: **grid of cells**; each cell typically contains **one tree**.
- The hero **auto-marches** through the grid row by row (on rails).
- The hero **auto-attacks** trees, earning gold per tree felled.
- Card deck: gold buys cards, timer draws cards to hand, hand limit 3-5.
- Card types: special attacks (single target, combo, AoE), buffs, debuffs.
- Status effects: burning (DoT + spread), poisoning (DoT + debuff), freezing.
- Each run is self-contained — **score/highscore only**, no meta-progression.

## Unity Compilation Workflow (CRITICAL — applies to all agents)
After creating or modifying **any** C# script, you **must** complete all four steps before committing:
1. **Save scene and project first** — `execute_menu_item("File/Save Project")` before any import/refresh/test. This prevents Unity modal "Save Scene" and "Reload Scene" popups that block MCP automation. If play mode is active, exit it first (`manage_editor(action="stop")`).
2. **Refresh asset** — `manage_asset(action="import")` on each changed `.cs` file so Unity generates/updates `.meta` files and triggers domain reload.
3. **Wait for recompilation** — check the `editor_state` resource's `isCompiling` field or sleep briefly until the domain reload finishes.
4. **Check console** — `read_console(types=["error","warning"])`. Fix every error and evaluate every warning before committing.

**If Unity is not running**, use CLI batch mode:
```bash
UNITY_VERSION=$(sed -n 's/^m_EditorVersion: //p' "Wildcard Forest/ProjectSettings/ProjectVersion.txt")
"$UNITY_PATH" -batchmode -nographics -projectPath "Wildcard Forest" -logFile /tmp/unity-compile.log -quit
grep -E "error CS[0-9]+" /tmp/unity-compile.log
```

**Before running tests:** Always save scene and project first (`execute_menu_item("File/Save Project")`). Tests that load scenes will trigger "Save modified scene?" popups if the current scene has unsaved changes, blocking the test runner indefinitely.

**Enforcement:** A pre-commit hook (`.githooks/pre-commit`) rejects any commit that stages `.cs` files without their corresponding `.meta` files. This hook requires: `git config core.hooksPath .githooks` (already set in this repo). The hook also runs EditMode and PlayMode tests automatically.

Do **not** rely on `dotnet build` — it misses Unity-specific issues (assembly references, namespace collisions, missing meta files).

Do not continue to the next task if there are compilation errors.

`.meta` files must be committed alongside their corresponding assets. Never leave `.meta` files untracked.

## Scene Management
The game scene (`Assets/_Project/Scenes/GameScene.unity`) auto-creates on recompile if missing via `GameSceneCreator.AutoCreateIfMissing()`. Do NOT recreate the scene to fix issues — instead:

- **Broken references:** Run `Wildcard Forest > Validate Scene References` (repairs null SerializeField refs in-place).
- **New components:** Add them to the existing scene via editor scripts or `ValidateSceneReferences`.
- **Scene file must be committed** — it is the single source of truth for runtime wiring.

Never hand-edit `.unity` YAML files. Always use SerializedObject/SerializedProperty in editor scripts for scene modifications.

## Scene Wiring & ScriptableObject Defaults (CRITICAL — applies to all agents)
After creating **any** new MonoBehaviour or ScriptableObject config, you **must** complete these steps before committing:

**MonoBehaviours:**
1. **Add to scene** — Create a GameObject (or add component to an existing GO) via Unity MCP or editor script.
2. **Wire serialized references** — Set all `[SerializeField]` fields on the new component AND on any existing components that reference it (e.g., GameBootstrap).
3. **Verify** — Confirm the component exists and refs are non-null.

**ScriptableObject configs:**
1. **Create default asset** — at the time the script is written, not deferred.
2. **Set default values** — Patch all serialized fields with sensible defaults.
3. **Wire into consumers** — Assign the asset to every `[SerializeField]` that references it.

**Enforcement:** Plan acceptance criteria **must** include:
- "All new MonoBehaviours are present as components on GameObjects in the active scene"
- "All new ScriptableObject configs have default assets created with sensible values"
- "All `[SerializeField]` references on GameBootstrap and other composition roots are wired (not null)"
- "Verified before commit"

## Testing Requirements (CRITICAL — applies to all agents)

**Lesson learned:** Smoke tests that verify serialized fields are non-null provide NECESSARY but NOT SUFFICIENT coverage. They confirm editor wiring exists but do NOT verify runtime behavior works. **Behavioral tests that exercise actual code paths are mandatory for every feature.**

### Test categories (ALL required for new features):

**1. Smoke tests — verify editor wiring:**
- For each new ScriptableObject config asset: load via `AssetDatabase.LoadAssetAtPath<T>`, assert non-null, assert critical properties have real values.
- For each composition-root component (GameBootstrap): verify serialized SO references are non-null after scene load.
- For each new MonoBehaviour: verify component exists in scene and its `[SerializeField]` references are wired.

**2. Behavioral unit tests — verify runtime logic:**
- **ALWAYS** write for new Core-assembly logic (pure C#, no Unity dependencies).
- **ALWAYS** write when modifying existing Core logic (e.g., GridModel, combat formulas).
- Test the ACTUAL code path, not just that data exists.
- Test edge cases: null configs, out-of-range values, event ordering, struct copy semantics.
- **Watch for value-type pitfalls**: structs are copied by value. Verify that event handlers reading from the model see the UPDATED state, not a stale copy.

**3. Feature integration tests — verify feature works end-to-end:**
- **ALWAYS** write for new user-visible features (not just new classes).
- Test the full chain: "when X happens, Y is called, which causes Z to update."
- **Think from the player's perspective**: "what will the player SEE?" Then write a test for the code path that produces that visible result.

**4. Regression tests — verify bug fixes:**
- **ALWAYS** write a test that reproduces the bug BEFORE fixing it (test should fail on old code).
- The test must pass after the fix and prevent recurrence.

### When to write tests:
- **New pure-C# logic** (Core assembly): Categories 1 + 2 + 3.
- **New ScriptableObject configs**: Category 1 (smoke) + 3 (feature integration).
- **New MonoBehaviour wiring**: Category 1 (smoke) + 3 (feature integration).
- **New features (any complexity)**: Categories 1 + 2 + 3. **A feature without behavioral tests is NOT complete.**
- **Bug fixes**: Category 4 (regression) always. Categories 2 + 3 if the bug area was previously untested.
- **Trivial changes** (rename, comment, cosmetic): Tests optional.

### Test patterns (match existing conventions):
- Framework: NUnit 3
- EditMode tests: `Assets/_Project/Tests/EditMode/` with `WildcardForest.Tests.EditMode.asmdef`
- PlayMode tests: `Assets/_Project/Tests/PlayMode/` with `WildcardForest.Tests.PlayMode.asmdef`
- Naming: `[ClassName]Tests.cs`, methods: `[Action]_[Condition]_[ExpectedResult]()`
- Setup: factory methods (`Make*`, `Create*`), `[SetUp]` for shared state
- Assertions: `Assert.AreEqual(expected, actual, tolerance, message)` with descriptive messages

**Enforcement:** After writing tests, run them and fix any failures before committing. **A feature is NOT complete until it has passing behavioral AND integration tests, not just smoke tests.**

## Code Architecture
- **Assembly boundaries**: `WildcardForest.Core` (pure C#, no Unity) vs `WildcardForest.Runtime` (MonoBehaviours, cross-assembly wiring).
- **Composition root**: `GameBootstrap` owns cross-assembly wiring; no `FindObjectOfType` in production code.
- **Thin MonoBehaviours**: wire references, forward events, display state. Extract complex logic to services/models.
- **Data-driven**: tunable values live in ScriptableObject configs (`GridConfig`, `HeroConfig`, etc.).
- **Runtime injection**: `GameBootstrap` injects SO references into Hero components at runtime via `Initialize()` / `SetConfig()` methods — do not rely solely on prefab instance serialized overrides.
- **Event channels**: Use ScriptableObject-based event channels (`GameEvent<T>`) for decoupled communication.

## Output Quality Bar (all agents)
- No vague statements without mechanics (e.g., "feels good" without a measurable point).
- Every rule should include numbers when possible (seconds, costs, stacks, multipliers).
- Do not invent new systems (e.g., meta progression, offline sim, F2P).

## Commit Rules (Conventional Commits)
If commits are created, use Conventional Commits:
- **Commit message (subject + body) always in English**.
- Format: `type(scope): short imperative summary`
- Types: `feat`, `fix`, `docs`, `chore`, `refactor`, `test`, `build`, `ci`, `perf`, `revert`
- Scope optional, but preferred (e.g., `hero`, `grid`, `cards`, `economy`)

Additional rules:
- Breaking changes only if necessary (optional `!` after `type(scope)` or `BREAKING CHANGE:` in the body)
- Commit body is required and must summarize what was implemented (key files and behavior changes in 2-5 bullets)
- Do not create commits unless explicitly requested (default: prepare local changes only)

Examples:
- `feat(hero): add runtime SO injection via GameBootstrap`
- `fix(grid): prevent NullRef in GridManager when hero advances past generated rows`
- `test(combat): add PlayMode tests for attack state transitions`
