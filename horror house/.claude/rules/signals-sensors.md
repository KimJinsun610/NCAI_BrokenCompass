---
paths:
  - "Assets/_Game/Flow/Sensors/**"
  - "Assets/_Game/Flow/SpaceZones.cs"
  - "Assets/_Game/Scripts/Rules/**"
  - "Assets/_Game/Scripts/FinalRules/**"
  - "Assets/_Game/Scripts/Core/SensingRules*"
  - "Assets/_Game/Scripts/Direction/JudgeTarget*"
---

# 신호 규칙 · 센서 함정

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

## 신호 규칙

- 응시·근접 샘플은 **0.1초 고정 간격**(반드시 **누산기** — 아래 「센서 함정」), 응시는 대상이 없어도 빈 ID로 보냅니다. 판정 시간은 `Tick`으로만. `NightBegan`·`NightEndAccepted`는 NightRun이 만들므로 보내지 않습니다.
- **같은 순간 순서:** `Tick` → `PassageCompleted` → `ZoneExited` → `InspectionCompleted` → `SpaceExited`.
- **대상 ID**는 소문자·숫자·점이며 데이터와 글자까지 같아야 합니다(예: `toilet.stall.inner`, `inspect.K-3`).

## 센서 함정

- **0.1초 고정 간격은 반드시 누산기로 구현하십시오**(`_acc += dt; while (_acc >= 0.1f) { _acc -= 0.1f; … }`). `Time.time` 게이트는 드리프트해 3초 응시가 3.4초가 됩니다.
- **`JudgeTarget.IdOf`는 `GetComponentInParent`로 ID를 찾습니다.** 콜라이더 없는 빈 오브젝트는 레이가 못 맞힙니다. 대상에는 작은 `BoxCollider`를 붙이고 Renderer는 끕니다.
- 손전등 상태는 바뀔 때마다 **그리고 밤 시작 직후 현재 상태 1회** 보내야 합니다. 유예 타이머는 코어가 셉니다.
- 재시작 뒤 같은 공간에서 다시 시작하면 `SpaceZones`가 「바뀔 때만」 보내므로 `EventBus.NightRestarted`에서 기억을 비웁니다 — 공간 신호를 새로 만들 때도 같은 함정을 확인하십시오.
