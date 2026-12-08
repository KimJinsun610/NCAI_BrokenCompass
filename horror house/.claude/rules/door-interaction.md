---
paths:
  - "Assets/_Game/Flow/Interaction/**"
  - "Assets/_Game/Flow/Sensors/DoorRelay*"
  - "Assets/_Game/Flow/Editor/DoorPolicyBuilder*"
  - "Assets/_Game/Resources/DoorPolicy*"
---

# 문 상호작용 (`Assets/_Game/Flow/Interaction/`)

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

- `PlayerInteractor`(조준·게이트·판정 출처) · `DoorHandle`(벤더 `DoorScript` 여닫기) · `InteractionHud`(조준선·안내). 사거리 1.8m, `SphereCast` 반경 6cm, **트리거 무시**(벤더 트리거 상자가 커서 서 있기만 해도 잡힘, 반경 0이면 양문 틈으로 빠짐).
- **판정 출처가 핵심입니다.** 상호작용기가 **조준한 그 문에만** `DoorRelay.BeginPlayerMove()`를 걸어 `ActionSource.Player`를 못 박습니다. 그래서 첫 프레임에 벤더 문의 `controls.openButton`을 `KeyCode.None`으로 거둡니다 — 빼면 한 프레임에 두 번 열리고 출처를 잃습니다.
- **`Assets/NOT_Lonely/`를 타입으로 참조하지 않습니다.** `DoorHandle`이 리플렉션으로 씁니다.
- 열리는 문은 `Resources/DoorPolicy.asset`(`Storage` / `Openable` / `Sealed`)이 정합니다. 잠긴 문은 움직이지 않으므로 판정 신호도 나가지 않습니다.
