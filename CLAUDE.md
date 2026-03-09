# Project Instructions

## Unity Workflow

After creating or modifying C# files, always refresh assets, recompile, and check for errors before proceeding:

- **If Unity MCP is available:** Use the compilation gate in `.agents/skills/unity-developer/rules/compilation-gate.md` (save project, import assets, wait for recompile, check console).
- **If Unity is not running:** Use CLI batch mode per `.agents/skills/unity-developer/rules/cli-compilation-gate.md`:
  ```bash
  UNITY_VERSION=$(sed -n 's/^m_EditorVersion: //p' "Wildcard Forest/ProjectSettings/ProjectVersion.txt")
  "$UNITY_PATH" -batchmode -nographics -projectPath "Wildcard Forest" -logFile /tmp/unity-compile.log -quit
  grep -E "error CS[0-9]+" /tmp/unity-compile.log
  ```

Do not continue to the next task if there are compilation errors.

`.meta` files must be committed alongside their corresponding assets. Never leave `.meta` files untracked.
