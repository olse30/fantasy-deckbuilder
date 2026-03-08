# Unity Developer Skill — Axe & Aether

**Project:** Axe & Aether: The World Forest
**Engine:** Unity 6 (URP)
**Language:** C#

## Overview

This skill defines Unity-specific rules that GSD agents must follow when planning, executing, and verifying phases. These rules supplement `CLAUDE.md` with agent-role-specific guidance.

## Implementation Modes

The project supports two implementation modes for C# work. Choose based on your environment:

| Mode | When to Use | Gate Rule |
|------|-------------|-----------|
| **MCP Mode** (default) | Unity editor is open with MCP plugin active | `rules/compilation-gate.md` |
| **CLI Mode** | No MCP available, or explicit preference for CLI workflow | `rules/cli-compilation-gate.md` |

Both modes enforce the same quality bar: zero compilation errors, all tests passing, .meta files staged, scene wiring validated. They differ only in *how* verification is performed (MCP tools vs Unity CLI batch commands).

## Rules

| Rule File | Applies To | Summary |
|-----------|-----------|---------|
| `rules/mcp-availability-gate.md` | **ALL agents doing C# work** | Check environment and select MCP or CLI mode. If neither is available: STOP. |
| `rules/compilation-gate.md` | executor, debugger (MCP mode) | MCP-based Unity compilation verification + executor checklist gate |
| `rules/cli-compilation-gate.md` | executor, debugger (CLI mode) | CLI batch mode compilation verification + log parsing + `-executeMethod` helpers |
| `rules/phase-criteria.md` | roadmapper, planner, verifier | Compilation/Play Mode hard gates + scene wiring + testing criteria every phase must include |
| `rules/architecture-target.md` | planner, researcher | Target architecture patterns and migration strategy |

## Key Conventions

- **Assembly boundaries**: `AxeAndAether.Core` (pure C#, no Unity) vs `AxeAndAether.Runtime` (MonoBehaviours)
- **Composition root**: `RunDirector` owns system references; no `FindObjectOfType` in production code
- **Data-driven**: tunable values live in `*TuningConfig` ScriptableObjects
- **Testing**: NUnit 3, EditMode only, co-located `Tests/` directories
- **Input**: New Input System package only, no `UnityEngine.Input` static methods

## Namespace Shadows (compile-error risk)

These WILL cause compile errors if used unqualified:

| Shadow | Shadows | Fix |
|--------|---------|-----|
| `AxeAndAether.Core.Math` | `System.Math` | Always `System.Math.Max`, `System.Math.Abs` etc. |
| `AxeAndAether.Player.Debug` | `UnityEngine.Debug` | Always `UnityEngine.Debug.Log` in `AxeAndAether.Player.*` |
| `AxeAndAether.Core.Grid.GridStateModel` | `AxeAndAether.World.GridState.GridStateModel` | Always fully qualify |

## When to Load Rules

- **Any C# work (ALWAYS)**: Load `mcp-availability-gate.md` FIRST — determines whether to use MCP or CLI mode
- **Planning a phase**: Load `phase-criteria.md`, `architecture-target.md`
- **Executing a plan (MCP mode)**: Load `compilation-gate.md`
- **Executing a plan (CLI mode)**: Load `cli-compilation-gate.md`
- **Verifying a phase**: Load `phase-criteria.md`, plus the gate matching your mode
- **Debugging**: Load the gate matching your mode
- **Creating a roadmap**: Load `phase-criteria.md`
