# Architecture Target — Migration Strategy

**Applies to:** gsd-planner, gsd-phase-researcher
**When:** Planning phases, researching phase implementation

## Target vs Current Architecture

- `.agents/skills/unity-developer/SKILL.md` — **TARGET architecture.** This defines the patterns, conventions, and best practices all NEW code should follow. The existing codebase may not conform — that's expected.
- `docs/architecture/code-architecture-reference.md` — **CURRENT architecture.** Documents existing patterns. Read this to understand what's already built, but new code should migrate toward the SKILL.md target.

## Gradual Migration Strategy

- All **new code** follows SKILL.md patterns
- When a task **touches existing code**, refactor touched files toward SKILL.md patterns
- Do NOT create dedicated refactoring tasks unless the phase goal requires it
- Note migration opportunities in task `<action>` sections: "Refactor [file] toward target architecture while implementing [feature]"

## Include in Generated PLAN.md Context Sections

When the planner generates PLAN.md files, include the target architecture reference in each plan's `<context>` section:

```xml
<context>
@.planning/PROJECT.md
@.planning/ROADMAP.md
@.planning/STATE.md
@.agents/skills/unity-developer/SKILL.md
</context>
```

This ensures executors have access to the target architecture patterns without needing to discover them.
