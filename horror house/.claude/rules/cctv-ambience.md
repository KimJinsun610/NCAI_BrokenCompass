---
paths:
  - "Assets/_Game/Flow/Cctv/**"
  - "Assets/_Game/Flow/Ambience/**"
  - "Assets/_Game/Resources/Cctv/**"
  - "Assets/_Game/Resources/CctvConfig.asset"
  - "Assets/_Game/Resources/AmbienceConfig.asset"
---

# 경비실 CCTV · 엠비언트 (런타임 자동 설치)

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

- **CCTV** `Assets/_Game/Flow/Cctv/`(`CctvSystem`·`CctvConfigSO`·`CctvOnlyVisible`), `Resources/CctvConfig.asset`, 셰이더 `Resources/Cctv/CctvScreen.shader`.
  - 320×240 RT 하나, 카메라 5대 중 고른 채널만 한 프레임 켜서 그립니다. 카메라마다 자식 IR 스폿을 그리는 동안만 켭니다. **노이즈는 작게** — 화면이 플레이어 후처리를 한 번 더 거칩니다.
  - `Old CRT Monitor`는 **로컬 Z가 위, −Y가 앞**입니다.
  - `CctvOnlyVisible`을 붙인 물체는 CCTV 카메라에만 보입니다(그림자 끔).
  - 화면 속 사람·얼굴 점프스케어 중에는 채널 잠금(`ChannelLocked`). K1 판정은 그만보기(`PlayerLeftView` → `SignalKind.CctvLeft`) 위반(`KeepWatchingJudge`).
- **엠비언트** `Assets/_Game/Flow/Ambience/`, `Resources/AmbienceConfig.asset`. 바탕·룸톤·불안 레이어·원샷 네 겹, 구간은 `EventBus.BandChanged`(청각)로만 받습니다. 공개 API `AmbiencePlayer.PlayAt` · `PlayStinger` · `Duck`.
- 설치 방식: `RuntimeInitializeOnLoadMethod(AfterSceneLoad)` + `SceneManager.sceneLoaded`(흐름이 Main→Loading→PlayScene이라 첫 씬만 보면 놓칩니다). 런타임 오브젝트에 `DontSave`를 붙이지 않습니다(CLAUDE.md §5 15번).
