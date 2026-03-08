# Rule: Unity Environment Gate

**Priority:** BLOCKING — must pass before any C# file creation, modification, or commit.

## Problem

Executor agents spawned with `isolation: "worktree"` or in CLI-only environments have historically bypassed the compilation gate entirely because Unity MCP tools were unavailable. They used `--no-verify` to skip pre-commit hooks, shipped broken commits with compile errors and missing .meta files, and dumped cleanup onto the user. Phase 11 shipped 5 compile errors and 4 test failures across 40+ files because no executor ever ran the code.

## Rule

**Before writing or modifying ANY `.cs` file, the agent MUST determine which implementation mode to use.**

### Step 1: Check MCP Availability

Call any lightweight MCP tool:

```
manage_editor(action="telemetry_ping")
```

or

```
read_console(types=["error"], count=1)
```

### Step 2: Select Mode

#### If MCP is available → **MCP Mode**

Proceed normally. Follow `compilation-gate.md` after every script change.

#### If MCP is NOT available → Check for CLI Mode

Check if Unity is installed and the CLI gate can be used:

```bash
UNITY_VERSION=$(sed -n 's/^m_EditorVersion: //p' "Wildcard Forest/ProjectSettings/ProjectVersion.txt")
UNITY_PATH="/c/Program Files/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity.exe"
[ -x "$UNITY_PATH" ] && echo "CLI mode available" || echo "CLI mode NOT available"
```

**If Unity CLI is available → CLI Mode.** Follow `cli-compilation-gate.md` after every script change. Use `CliBatchHelper` via `-executeMethod` for scene wiring and SO creation.

**If neither MCP nor Unity CLI is available → STOP.**

1. **Report back to the orchestrator** with a clear message:
   - "Neither Unity MCP nor Unity CLI is available in this environment."
   - "Cannot run compilation gate (asset import, console check, .meta generation)."
   - "Refusing to create/modify C# files without compilation verification."
2. **Do NOT use `--no-verify`** to bypass the pre-commit hook. Ever.
3. **Do NOT commit `.cs` files** without their `.meta` files.
4. **Do NOT mark the task as completed.** Mark it as blocked.

### Orchestrator responsibility

When spawning executor agents for C# work:

1. **Do NOT use `isolation: "worktree"`** for tasks that create or modify C# files — worktrees don't have Unity MCP access.
2. If worktree isolation is required for other reasons, the orchestrator must run the compilation gate itself after merging the worktree changes back.
3. Include this warning in the executor prompt: "If Unity MCP is not available, check if CLI mode is available. If neither, STOP and report back. Do not bypass compilation checks."

## Mode Summary

| Check | Mode | Gate Rule |
|-------|------|-----------|
| MCP `telemetry_ping` succeeds | MCP Mode | `compilation-gate.md` |
| MCP fails, `Unity.exe` exists | CLI Mode | `cli-compilation-gate.md` |
| Both fail | BLOCKED | Stop and report |

## Rationale

A commit that compiles is worth more than a fast commit that doesn't. The compilation gate exists because Unity-specific errors (namespace shadows, missing assembly refs, readonly struct issues, internal accessibility) are invisible to `dotnet build` and only caught by Unity's compiler. Skipping it guarantees broken commits.
