---
paths:
  - "Assets/_Game/**/*.cs"
---
# C# Architecture, Pitfalls & Coding Rules

## 1. Strict One-Way Assemblies
- `Assets/_Game/Scripts/` (`NightDuty.Core.asmdef`, refs `[InstructionDT]`): Pure adjudication, stats, program, paradox, inspection, duty, `NightRun` partials, `Tension/`. **MUST NOT reference presentation or `Assembly-CSharp`.** Emit `EventBus` events only.
- `Assets/_Game/Flow/` (`Assembly-CSharp`): Scene/core drivers (`NightRunDriver`, `TabletBridge`, `FlowAutoInstall`), sensors, interaction, CCTV, ambience, audio, direction, capture, presentation.
- `Assets/_Game/Tests/EditMode/` (`NightDuty.Tests.EditMode.asmdef`) & `Assets/_Game/Resources/` (runtime SOs, StandIns).
- Place new files by role: **Select** (`Direction`/`Program`) / **Judge** (`FinalRules`/`Inspection`) / **Score** (`Stats`) / **Present** (`Flow`). Menu prefix: `야간근무 ▸`.

## 2. Core Flow & Compat Traces
- Flow: `Sensors/Door/Cues -> NightRun.Send / Tick -> [FinalRuleBook -> FearAxisSystem.Apply | TensionDirector -> EventBus.DirectionEmitted -> DirectionStage | InspectionBoard]` -> `BandResolver (ratchet + day floor)` -> `EventBus.BandChanged / BandProgress`.
- End: `RequestEndNight` (04:00 unconditional; early exit via `CanEndShiftEarly`) -> `DaySummary` -> `EventBus.DayEnded` -> `PlayResultRouter`. Capture: `EventBus.Captured(axis)` once -> `CaptureDirector` -> `RestartAfterCapture` (or `DayEnded` if absent).
- Time: `Tick(Time.deltaTime)` real seconds (never multiply by time-scale). Real<->game min via `NightClock.…For(day)`. Snapshots via `ISnapshotable` (night start / 02:16 checkpoint).
- Entry points: `NightRun`, `EventBus`, `RestartPolicy`.
- **Do not use legacy compat traces in new code:** `DaySummary.ImprintAxis`/`Conflicts*`, `AxisCritical(FearAxis)` (subscribe to `Captured`), `FakeDayData` trust-100 display. Never revive 2026-10-03 deprecated systems (old 24-card builder, `DayDirector`, old `RuleBook`/`RuleWatcher`/`JudgeWorld`, old `EncounterDirector`/`ParadoxDirector`, `AnomalyCueDirector`, `ProximityProbe`, `BandTableSO`, `DayBriefText`, runtime harness, F3 console).

## 3. C# & Unity Pitfalls
1. **C# 9 max:** No file-scoped namespaces, `record`, or `global using`.
2. **No `NOT_Lonely` script refs** from `_Game` (breaks gitignored teammates' builds; prefab/material GUID refs OK).
3. `Editor` assemblies cannot reference `Assembly-CSharp`—use `Type.GetType("Name, Assembly-CSharp")` if needed.
4. `.csproj` only generates for assemblies with >=1 `.cs` file.
5. **Idempotent presentation:** `BandChanged` may fire with `from == to` (full rebroadcast).
6. **Always unsubscribe `EventBus` in `OnDisable`** (static—survives scene loads). Keep `EventBus.ClearAll()` + `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` (prevents duplicates when Domain Reload is disabled).
7. `AddComponent` runs `OnEnable` immediately before fields are set—don't rely solely on `OnEnable` for init.
8. **Lights:** Store original intensity before multiplying (multiplying current value decays exponentially).
9. Verify `NightRunDriver.OnDestroy` resets static switches (`NightRun.ProgramEnabled == false`) after Play.
10. **Linear color space:** Convert visible UI opacity via `Mathf.GammaToLinearSpace` before assigning to `CanvasGroup.alpha`.
11. **Out-of-view checks:** Never use `OnBecameInvisible()` (triggers on Scene/shadow cameras). Combine `GeometryUtility.TestPlanesAABB` + `Physics.Linecast` + N consecutive invisible frames.
12. Separate identification timers from forbidden-gaze timers.
13. **Never use `HideFlags.DontSave`** on runtime-spawned objects (leaks in editor). Clean leftovers with `Resources.FindObjectsOfTypeAll<GameObject>()`.

## 4. Coding Principles (Karpathy-based)
- **Think first:** State assumptions and options before coding; challenge overcomplicated plans.
- **Minimal code:** Solve only the request. No speculative SO fields, interfaces, base classes, or impossible-case error handling (keep intentional `DesignData` missing-ID exceptions).
- **Surgical diffs:** Every changed line must trace directly to the request. Do not reformat/refactor untouched code. Remove unused `using`/fields/methods you created; only report unrelated dead code.
- **Verify first:** Write failing EditMode tests before fixing judge/math bugs or adding new adjudication. Verify pre/post test parity on refactors and report verification method.
