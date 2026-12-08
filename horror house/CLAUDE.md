# CLAUDE.md — 야간근무 (Night Duty) Unity Project Rules

**Respond, document, and comment in Korean.**
**User:** 이성현(Lee) / "민" (same person). Never refer to user in 3rd person ("민이 ~한다"). Note requester in CHANGELOG if requested by 김진선(Kim).

## 1. Project & Source of Truth (Conflict Priority: Top Wins)
- **Game:** 야간근무 (Night Duty) — 1st-person rule-compliance horror (5 days, 00:00–04:00, 3 sensory axes capture at 100, trust never captures).
- **Engine:** Unity `6000.3.17f1` · URP `17.3` (Forward+) · New Input System `1.19`.
- **Workspace:** `G:\NCAI_BrokenCompass\horror house` is the Unity project root. Git root is one level up (`NCAI_BrokenCompass/`—never open git root in Unity).
- **Priority:**
  1. **야간근무 최종 기획서 (2026-09-30)** (Claude Docs `ebc9e369-d2e8-491c-ba8a-7b071e56a19e`; ignore 9/20 or 9/12 drafts) — top authority for rules/copy. Later user decisions in `CHANGELOG_야간근무.md` override it.
  2. `../Docs/Claude outputs/HANDOFF_야간근무_인수인계.md` (decisions, pitfalls, progress §6).
  3. `../Docs/Claude outputs/CHANGELOG_야간근무.md` (newest at top).
  4. This file (`CLAUDE.md`) & `.claude/rules/*.md`.
  5. `../Docs/형상관리_매뉴얼.md` (git/LFS).
- **Never copy rule texts, deltas, or threshold numbers into docs or hardcode DT values in C#.** Reference the source of truth; edit `.xlsx` for DT values (never hand-edit CSV or `*.g.cs`).
- **Do not re-litigate decided items.** Ask user before changing prior decisions.

## 2. Team, Folders & Git/LFS
- **이성현(Lee, `Programmer_Lee`):** System (`Assets/_Game/`, `Assets/3.1. Programmer_lee/`).
- **김진선(Kim, `Programmer_Jinsun`):** Client/UI/Audio (`Assets/3.2 Programmer_Kim/` — **read-only except `DevModePanel.cs` and `DevModePanel.NightDuty.cs`**).
- **Protected / Vendor:** Do not edit `Assets/1. Design/`. `Assets/NOT_Lonely/` is gitignored—never reference its scripts from `_Game` (use Prefab Variants in `Assets/_Game/Prefabs/`).
- **Git:** User runs all git commands. Never run git commands; ask user for git status. Provide commit message (`feat/fix/art/chore/docs:` Summary ~50 chars + why/gotchas) **only** when user says "내가 커밋할게".
- **LFS:** Ask user to check LFS lock before editing `.unity` or `.prefab`. Never bypass LFS or edit `.gitattributes`.
- Layout/ordinal changes (e.g., "세 번째 칸") alter rule semantics—always notify system owner (이성현).

## 3. Session Workflow & Token Discipline
- **Start:** Read `HANDOFF_야간근무_인수인계.md` §6 / `CHANGELOG` top entries as needed -> check Unity MCP (`editor_status` ready -> `console_status` 0 errors) -> ask user for git status -> confirm scope before starting.
- **Front-load questions:** Batch scope/exclusions/costly decisions into 1 message (max 4 questions). Once started, execute to completion; stop only on new ambiguity or destructive ops.
- **Destructive ops require confirmation:** `save_scene`, `switch_build_target`, `clear_baked_lighting`, `delete_asset`, `package_add/remove`, `set_*_settings`, scene/prefab edits.
- **Keep tool outputs tiny:** Filter/summarize inside scripts (counts, top N, anomalies only). Use Grep (`-C 2`) or line ranges for large files; never re-read unchanged files.
- **Batch calls & minimal diffs:** Combine similar queries. Run targeted tests during dev; run full EditMode (`async_tests: true`) once at phase end.
- **Screenshots:** Only to confirm a visual bug and verify its fix. Never leave capture files inside `Assets/`.
- **Never state unmeasured facts.** Verify counts/states from editor/code (`enumValueIndex` is ordinal, not enum value) and include measurement date.
- **Doc updates (once at session end, changed lines only):**
  - Prepend history/QA/sim results to top of `../Docs/Claude outputs/CHANGELOG_야간근무.md`.
  - Update `HANDOFF` progress/next tasks. Update `CLAUDE.md` / `.claude/rules/` only when rules change.
- **Concise reporting:** Output changed files, key diffs, test/failure summaries, and verification method. Suggest `/clear` after 1 topic. Don't suggest mid-session model swaps.
- **Subagents:** Only on user request (Explore agent allowed for wide searches; summarize results). Share exact type signatures; apply editor writes from main session only.
- **`/advisor` (Opus) — STRICT COST CONTROL:**
  - **Default = 0 calls.** Hard cap: **max 1 call per session.**
  - **Allowed ONLY at session start** (short context, before heavy reads/tool outputs) for genuinely ambiguous architecture or cross-system design trade-offs.
  - **NEVER call** for routine edits, clear-repro bugs, DT/doc updates, or final verification—use EditMode tests instead.
  - **NEVER call mid-task or before final reports** (re-reads entire session uncached on Opus). If stuck after 2–3 queries, ask the user directly.

## 4. Conditional Rules (`.claude/rules/`)
Auto-loaded by path in Claude Code; **read manually when working via MCP-only**:
- `csharp-coding.md` — assembly layers, flow, C# 9 & Unity pitfalls, Karpathy coding rules (`Assets/_Game/**/*.cs`)
- `game-design.md` — confirmed game rules, axes, bands, day floor, sensing, taboos (`Assets/_Game/Scripts/**`)
- `unity-mcp.md` — Unity CLI/MCP ops, scene/asset safety, verification, IMGUI
- Domain rules: `audio.md`, `cctv-ambience.md`, `design-data.md`, `door-interaction.md`, `scene-lighting.md` (read before touching lighting/shaders!), `signals-sensors.md`
