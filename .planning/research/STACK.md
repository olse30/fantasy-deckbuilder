# Stack Research

**Domain:** Real-time deckbuilder game (Unity 6, low-poly 3D, top-down camera)
**Researched:** 2026-03-08
**Confidence:** HIGH

## Recommended Stack

### Core Technologies

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Unity 6.3 LTS | 6000.3.x | Game engine | Latest LTS release (Dec 2025), supported through Dec 2027. Quarterly updates through 6.7 LTS in 2026. Use 6.3 over 6.0 for unified render pipeline improvements and stability fixes. |
| URP (Universal Render Pipeline) | 17.x (bundled) | Rendering | The only forward-looking render pipeline -- Built-in RP officially deprecated starting 6.5. URP handles low-poly 3D beautifully with minimal configuration. HDRP is overkill for this art style. |
| C# (.NET Standard 2.1) | Bundled | Programming language | Unity 6 constraint. CoreCLR coming in future releases but not stable yet -- stick with Mono for now. |
| New Input System | 1.16.x+ | Player input | Installed by default in Unity 6 projects. Legacy Input Manager is maintenance-mode. New system supports action maps for clean card-play bindings (mouse click, keyboard shortcuts, gamepad). |

### Data Architecture

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| ScriptableObjects | Built-in | Card definitions, status effects, shop items, run config | Unity's official recommendation for data-driven architecture. Cards are pure data -- ScriptableObjects let designers create new cards without touching code. Unity published a Unity 6 edition of their SO architecture e-book specifically for this pattern. |
| ScriptableObject Events | Built-in (custom pattern) | Decoupled communication between systems | Event channels as ScriptableObject assets. Card played, tree felled, score changed -- systems subscribe without direct references. Eliminates singletons and tight coupling. Pattern from Unity's official PaddleGameSO sample project. |
| ScriptableObject Variables | Built-in (custom pattern) | Shared runtime state (gold, score, hand size) | Runtime-writable SO variables that UI and game systems can observe. Reset on run start. Avoids global statics and makes state testable. |

### UI System

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| uGUI (Unity UI) | Built-in | Card hand, HUD, shop overlay, score display | For a real-time card game with animated card draws, fan layouts, and drag-to-play interactions, uGUI is the pragmatic 2025 choice. Full Animator/DOTween support, world-space canvas for 3D card rendering, mature drag-and-drop. UI Toolkit is the future but lacks animation parity and has friction with dynamic runtime UI like card hands. |
| DOTween (free) | 1.2.790+ | UI animation, card movement, tween sequences | Industry-standard tweening. Card draw animations, fan-out, play-to-target, burn effects, score popups. Zero-alloc, chainable API. Confirmed Unity 6 compatible (Dec 2025 release). Use free version -- Pro visual editor is unnecessary for code-driven animations. |
| TextMeshPro | Built-in (via uGUI) | Card text, damage numbers, UI labels | Bundled with Unity. Rich text, SDF rendering, outline/glow effects for damage numbers. Works with uGUI natively. UI Toolkit uses TextCore (TMP-based) but through a different API. |

### Camera and Visual Effects

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Cinemachine 3 | 3.1.x (bundled) | Top-down camera, screen shake, smooth follow | Built for exactly this use case. CinemachineCamera with Transposer body for fixed top-down offset, Follow component tracks the auto-marching avatar. World Up Override handles the top-down orientation correctly. Screen shake via Noise component for impact feedback. |
| Shader Graph | Bundled with URP | Low-poly stylized shaders, card glow effects | Node-based shader creation without HLSL. Flat-shaded low-poly look, card highlight/glow effects, status effect overlays (burning, frozen). URP-native, no compatibility issues. |
| VFX Graph | Bundled with URP | Particle effects for card abilities, tree destruction | GPU-based particle system -- can render thousands of particles for AoE spell effects, tree splinters, burning/poison VFX. Supports meshes as particles (debris). Significantly more performant than legacy Particle System for complex effects. |
| Legacy Particle System | Built-in | Simple effects (gold pickup sparkle, ambient particles) | Use alongside VFX Graph for simple effects where VFX Graph setup overhead is not justified. Both can coexist. |

### Async and Timing

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| UniTask | 2.5.x+ (via Git URL) | Timer-based card draws, async game flow, cancellation | Zero-alloc async/await built for Unity. The card draw timer, cooldown management, and async game flow (run start, run end, shop transitions) benefit from proper async patterns with CancellationToken support. Unity 6's built-in Awaitable is a subset of UniTask and lacks WhenAll/WhenAny, PlayerLoopTiming control, and other production features. |

### Object Pooling and Performance

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| UnityEngine.Pool | Built-in | Tree objects, VFX instances, card UI elements, damage numbers | Unity's built-in ObjectPool<T> and LinkedPool<T>. No external dependency needed. Pool trees (spawned/despawned as avatar marches), card UI elements (draw/discard cycle), and particle instances. Custom pooling only if you need warmup or size-capped pools with eviction. |

### Audio

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Unity Audio (built-in) | Built-in | SFX and music playback | For a score-chasing arcade game, built-in audio is sufficient. Card play sounds, tree chop impacts, ability SFX, ambient forest audio, background music. No adaptive music system needed. FMOD is overkill unless audio becomes a differentiator later -- easy to migrate if needed since audio is typically loosely coupled. |

### Asset Management

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Addressables | 2.3.x+ | Card art, prefab loading, VFX assets | Resources folder increases build size and startup time with every asset. Addressables handle async loading, memory management, and dependency resolution automatically. Essential for the card pool (potentially dozens of card prefabs/sprites) and VFX assets. Start with Addressables from day one -- retrofitting is painful. |

### Testing

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Unity Test Framework | 1.4.x+ (bundled) | EditMode and PlayMode tests | NUnit 3.5 based. EditMode tests for card logic (damage calc, status effects, deck manipulation, shop pricing) -- these are pure C# and fast. PlayMode tests for integration (card draw timer, UI interactions, grid generation). Project requires both per the constraints. |
| NSubstitute | 5.x (via NuGet) | Mocking for unit tests | Lightweight mocking framework. Mock event channels, card databases, and RNG for deterministic tests. NSubstitute over Moq because it has simpler syntax and fewer Unity compatibility issues. |

### Procedural Generation

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Custom grid system | N/A | Forest grid generation | The forest grid is simple enough (rows of cells with trees/loot/enemies) that a custom system is correct. No need for TileWorldCreator or WFC -- the auto-march means rows generate ahead of the avatar and despawn behind. A simple row-based generator with weighted random placement using Mathf.PerlinNoise for density variation is sufficient. |

### Development Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| Unity 6.3 LTS Editor | Development environment | Install via Unity Hub. Set project to URP 3D template on creation. |
| Rider or VS Code | Code editor | Rider preferred for Unity development (built-in Unity support, debugging, test runner). VS Code with C# Dev Kit is the free alternative. |
| Unity Version Control (PlasticSCM) or Git LFS | Version control for assets | Git for code. Large binary assets (textures, models, audio) need LFS. PlasticSCM is free for Unity teams up to 3 and handles binaries natively. |
| Unity Profiler | Performance profiling | Built-in. Verify 60fps target. Profile card draw/discard cycles, grid generation, and VFX. |
| Unity Memory Profiler | Memory analysis | Catch SO reference leaks, pool sizing issues, texture memory. |

## Installation

```bash
# Unity Package Manager (via manifest.json or Package Manager window)
# These are installed automatically with URP template or via Package Manager:
# - com.unity.render-pipelines.universal (URP)
# - com.unity.cinemachine (Cinemachine 3)
# - com.unity.shadergraph (Shader Graph)
# - com.unity.visualeffectgraph (VFX Graph)
# - com.unity.inputsystem (New Input System)
# - com.unity.addressables (Addressables)
# - com.unity.test-framework (Test Framework)
# - com.unity.textmeshpro (TextMeshPro)

# Add to manifest.json dependencies for external packages:
# UniTask (via Git URL):
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask"

# DOTween: Install via .unitypackage from https://dotween.demigiant.com/download.php
# Run DOTween Setup from Tools > Demigiant > DOTween Utility Panel after import

# NSubstitute: Add via NuGet or copy DLL to Assets/Plugins/Editor/
```

## Alternatives Considered

| Recommended | Alternative | When to Use Alternative |
|-------------|-------------|-------------------------|
| uGUI | UI Toolkit | If building a sequel or in 2027+ when UI Toolkit animation support matures. UI Toolkit is better for menus/settings screens -- consider hybrid if those become complex. |
| UniTask | Unity Awaitable | If you want zero external dependencies and only need simple frame-delay awaits. Awaitable lacks WhenAll, WhenAny, and fine PlayerLoopTiming. |
| DOTween | LeanTween | Never -- LeanTween is abandoned. DOTween is actively maintained and has larger community. |
| DOTween | Unity Animation | For complex character animations only. Overkill for UI tweens and procedural motion. |
| Built-in Audio | FMOD | If audio design becomes a core differentiator (adaptive music, complex sound design). FMOD is free under $500K revenue. Migration is straightforward. |
| Custom grid gen | TileWorldCreator 4 | If the grid becomes significantly more complex (multi-biome, elevation, non-rectangular). Current auto-march row design does not warrant it. |
| UnityEngine.Pool | Custom pool | If you need pool warmup (pre-instantiate N objects), max-size capping with eviction, or cross-scene persistence. Built-in pool handles 90% of cases. |
| NSubstitute | Moq | Moq works but has had Unity IL2CPP compatibility issues and Castle.Core dependency weight. NSubstitute is lighter. |

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| Built-in Render Pipeline | Officially deprecated starting Unity 6.5. No new features, shrinking community support. | URP |
| Legacy Input Manager (UnityEngine.Input) | Maintenance-mode. No action maps, no rebinding, no composite bindings. | New Input System |
| Resources.Load() | Everything in Resources/ is included in build regardless of use. Increases build size and startup time. Cannot do incremental updates. | Addressables |
| Singletons for game state | Untestable, creates hidden dependencies, breaks with scene loading. | ScriptableObject variables and event channels |
| LeanTween | Abandoned/unmaintained. Last update years ago. | DOTween |
| Coroutines for game timers | No cancellation token support, GC allocation per StartCoroutine, no composition (WhenAll). Card draw timer and cooldowns need proper async. | UniTask |
| Mirror/Netcode for GameObjects | Project is explicitly single-player. Adding networking infrastructure adds complexity with zero value. | N/A |
| ECS/DOTS | Massive architectural overhead for a game of this scale. Row-based grid with <100 active objects does not need data-oriented design. Traditional MonoBehaviour + ScriptableObject is correct here. | MonoBehaviour + ScriptableObject architecture |
| Asset Store "card game frameworks" | Lock you into opinionated architecture that may not fit real-time (non-turn-based) card play. Custom is cleaner for this unusual real-time deckbuilder design. | Custom card system with ScriptableObject data |

## Stack Patterns by Variant

**If card pool grows beyond 50 unique cards:**
- Use Addressables with label-based loading (label: "cards-fire", "cards-ice")
- Load card art on-demand rather than preloading entire pool
- Pool card UI prefabs aggressively

**If VFX become complex (AoE spells with multi-stage effects):**
- Use VFX Graph exclusively (drop legacy Particle System)
- Create VFX sub-graphs for reusable components (impact flash, elemental trail)

**If audio needs grow (adaptive music per run phase):**
- Migrate to FMOD
- Built-in Audio Manager wraps AudioSource calls -- swap implementation behind interface

**If targeting Steam Deck or lower-end hardware:**
- Reduce VFX Graph particle counts via quality settings
- Use LOD groups on tree prefabs (already low-poly, but can simplify further)
- Pool aggressively -- target zero runtime instantiation after warmup

## Version Compatibility

| Package | Compatible With | Notes |
|---------|-----------------|-------|
| Unity 6.3 LTS | URP 17.x, Cinemachine 3.1.x, VFX Graph 17.x | All bundled, version-locked to editor |
| DOTween 1.2.790+ | Unity 6.x | Confirmed compatible Dec 2025 release |
| UniTask 2.5.x | Unity 6.x | Verify latest Git tag; maintained by Cysharp, frequent updates |
| NSubstitute 5.x | .NET Standard 2.1 | Works with Unity's managed runtime. Place DLL in Editor-only assembly. |
| Addressables 2.3.x | Unity 6.3 LTS | Use version bundled with editor to avoid version mismatch |

## Sources

- [Unity 6 Releases & Support](https://unity.com/releases/unity-6/support) -- Unity 6.3 LTS version and support dates (HIGH confidence)
- [Unity 6.3 LTS announcement](https://unity.com/blog/unity-6-3-lts-is-now-available) -- Feature details and render pipeline updates (HIGH confidence)
- [Render Pipelines strategy for 2026](https://discussions.unity.com/t/render-pipelines-strategy-for-2026/1710004) -- Built-in RP deprecation timeline (HIGH confidence)
- [Unity ScriptableObject Architecture e-book (Unity 6 edition)](https://unity.com/resources/create-modular-game-architecture-scriptableobjects-unity-6) -- Data architecture patterns (HIGH confidence)
- [PaddleGameSO sample project](https://github.com/UnityTechnologies/PaddleGameSO) -- SO event channel reference implementation (HIGH confidence)
- [DOTween official site](https://dotween.demigiant.com/) -- Version 1.2.790, Unity 6 compatibility (HIGH confidence)
- [UniTask GitHub](https://github.com/Cysharp/UniTask) -- Async patterns, comparison with Awaitable (HIGH confidence)
- [UniTask vs Awaitable discussion](https://github.com/Cysharp/UniTask/discussions/627) -- Feature comparison for Unity 6 (MEDIUM confidence)
- [UI Toolkit vs UGUI 2025 Guide](https://www.angry-shark-studio.com/blog/unity-ui-toolkit-vs-ugui-2025-guide/) -- UI system comparison (MEDIUM confidence)
- [Cinemachine 3 Top-Down docs](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineTopDown.html) -- Top-down camera setup (HIGH confidence)
- [VFX Graph documentation](https://docs.unity3d.com/6000.2/Documentation/Manual/VFXGraph.html) -- GPU particle system capabilities (HIGH confidence)
- [Unity Object Pooling tutorial](https://learn.unity.com/tutorial/use-object-pooling-to-boost-performance-of-c-scripts-in-unity) -- UnityEngine.Pool API (HIGH confidence)
- [Unity Test Framework docs](https://docs.unity3d.com/Packages/com.unity.test-framework@1.1/manual/index.html) -- EditMode/PlayMode testing (HIGH confidence)
- [Addressables best practices](https://unity.com/blog/engine-platform/addressables-planning-and-best-practices) -- Asset management strategy (HIGH confidence)
- [Input System 1.16/1.17 release](https://discussions.unity.com/t/release-input-system-1-16-0-1-17-0/1694828/1) -- Current version info (HIGH confidence)

---
*Stack research for: Fantasy Hero Deckbuilder (Unity 6, real-time deckbuilder, low-poly 3D)*
*Researched: 2026-03-08*
