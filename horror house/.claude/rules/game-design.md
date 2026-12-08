---
paths:
  - "Assets/_Game/Scripts/**"
---
# Confirmed Game Rules & Design Taboos (야간근무)

## 1. Scope & Core Mechanics
- **Run:** 5 days (`GameSession.FinalDay = 5`), 00:00–04:00 (real time: Day 1 15m, Day 2 12.5m, Day 3+ 10m via `NightClock.RealSecondsPerNightFor(day)`). Start in Security Room; 04:00 auto-ends; early shift-end via phone (`CanEndShiftEarly`).
- **Spaces (6):** Corridor, Classroom (1-1/1-3), Science, Restroom, Library, Security (`SpaceId`).
- **Rules & Orders:** `ProgramDirector` -> `FinalRuleBook` (Day 1 mixes 2 fake rules via `FakeRuleCatalog`). Orders: `InspectionDispatcher` + `DutyDispatcher` (W-series), 1 item per tablet message.
- **Encounters & Paradox:** Fixed date schedule (`ProgramDirector.FixedSchedule` -> `FixedEncounters`, never rolled by band). Timing: `TensionDirector` (climax in Window C) -> `DirectionStage`. Paradox: `ParadoxPlanner`/`ParadoxRun`/`UnavoidableRun` (10 stages).
- **Axes (`FearAxisSystem` 0–100):** Capture only. Increases on violation/failure; decreases only on accurate report, order completion, or night restart (no decay/passive gain). `Deltas.cs` is the sole delta source; `Deltas.SoftCap` = 95 for punishment/04:00 settlement/paused judging. Sensory axis == 100 locks run and emits `EventBus.Captured` once. Trust 100 is non-terminal (`IsTerminal`) and drives paradox only (never drawn in world). Warnings tracked per axis (`_warnByAxis`); punishment hits `PunishmentAxis()`.
- **Bands (`Bands.cs`):** Use `Bands.Of`/`OfTrust`/`OfAxis` only (never `value / 20`). Band3/Band4 are intentionally narrow (90–99 acts as pre-capture warning). Presentation reads `BandResolver.Shown` (ratchet, never decreases; restored only via `RestoreReached` on restart/absence).
- **Day Floor (`DayFloor.cs`):** Sets minimum presentation band per day (never raises survival axis or trust; never reaches Band4; guarded by `DesignInvariantTests`). Must call `SetDayFloor` before deck building.
- **Illuminance:** Managed centrally in `IlluminanceToneSO` (`Resources/IlluminanceTone.asset`). From Band 3, some lit ceiling lights tint red/flicker (`IlluminanceTint.AccentFrom`, `IlluminanceMap.PlanAccents`)—never touch off lights, encounter-tinted lights, or C4 green. Judge by axis/band only, never screen pixels.

## 2. Sensing & Controls
- **Gaze:** First visible collider at camera center (no wall/closed-door penetration); target change/occlusion resets streak to 0; fixed-step accumulator (`.claude/rules/signals-sensors.md`).
- **Proximity:** Horizontal distance (feet to floor anchor).
- **Space:** Follows `SpaceZones.cs` box order (first match; `OutOfScope` -> None; inside building -> Corridor; outside -> None; inclusive bounds).
- **Doors:** Distinguish `ActionSource.Player`/`Direction` (`.claude/rules/door-interaction.md`).
- **Controls:** Mouse Look + WASD, `E` interact, LMB flashlight, RMB tablet, `Tab` switch messages/rules, `R` battery, `Esc` pause. Reject any feature requiring new controls.

## 3. Hard Design Taboos
- **Never show axis values, deltas, violation popups, or gauges during play.** Results screen shows wording only (e.g., 「어김 / 지시를 따름」), no numbers.
- **Tablet shows rule body only**—never adjudication details.
- **Grade only actions explicitly required by rule text**—lore/reasons are not conditions.
- **Never add forced gaze or stay-death** to counter look-away play.
- **No mirrors or player reflections in restrooms.**
- **Never force cues just to satisfy a rule** (unpresented cue = unjudged, delta 0).
- **Never invent or alter rule/duty/message copy or destinations.**
- **Do not distort tablet font/UI by trust** (scrapped).
- **No new generic rule engine or large-scale refactor.**
