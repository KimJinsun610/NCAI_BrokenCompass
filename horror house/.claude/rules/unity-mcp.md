# Unity Editor, MCP & Verification Rules

## 1. Connection & Safety
- Check `editor_status` == `ready` before work (`unity status` / `unity command console_status`). If closed, ask user to open via Unity Hub. If open but unreachable, suspect Safe Mode (compile error).
- `com.unity.pipeline` must be in `Packages/manifest.json`. If MCP started before Unity, reconnect via `/mcp` after Unity opens.
- Background editor pauses compile/play ticks -> bring to front (`editor_focus` with notice, or ask user).
- **Never trigger modal dialogs** (freezes MCP). Never print/share `Library/Pipeline/.unity-pipeline-port`.
- `eval` / `run_script`: read-only allowed; ask confirmation for any mutating execution.
- **Scene/Asset edits:** When editor is connected, use editor commands (`set_component_properties`, `save_scene`)—never hand-edit `.unity`/`.prefab`/`.asset` YAML. Check LFS lock first.

## 2. Verification & Play Mode
1. After code edits: `recompile` -> `recompile_status` -> `console_status` (0 errors).
2. **Save scene before `run_tests`** (unsaved scene modal freezes editor). Run full EditMode with `async_tests: true` and compare with prior run (report unrelated failures).
3. Play test in `Assets/0. Main/01 Scene/PlayScene.unity` using DevMode (`-` key, `DevModePanel`).
4. `set_component_properties` does not work in Play mode -> use `eval`. `FindAnyObjectByType` ignores DontSave objects.
5. If build scene list is stale after merge, restart Unity **without saving**.
6. Check illuminance in **Game view** (green Scene view = debug draw mode). `capture_game_view` saves relative to `Assets/`—never leave captures in project.
7. **Known harmless console warnings:** `Account API did not become accessible...`, 1 `referenced script missing` on Result->PlayScene transition, 2 warnings in `1. Design/SuccessEndingSequence`.
8. `redefinition of '_CameraDepthTexture_TexelSize'` -> missing per-PC vendor shader fix (see `.claude/rules/scene-lighting.md`).
9. **IMGUI (`DevModePanel`):** Queue button actions via `Later(...)` for Update, restore `GUI.matrix` in `finally`, avoid unsupported symbols (`✔✖⚠■`).
