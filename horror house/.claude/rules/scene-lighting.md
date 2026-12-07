---
paths:
  - "**/*.lighting"
  - "**/*.shader"
  - "Assets/2. Art/**"
  - "Assets/NOT_Lonely/**"
  - "**/*Light*"
  - "**/*Illuminance*"
---

# 씬 · 라이팅 · 환경

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

## 씬과 라이팅

- 조도 연출용 라이트는 **Point/Spot + Realtime**입니다. Mixed는 간접광이 남습니다.
- **벤더 데모씬의 조명은 전부 Area Light(베이크 전용)** 이라 실시간으로 켜고 꺼도 반영되지 않습니다.
- Additional Light Shadow 아틀라스가 2048이라 그림자를 던지는 등이 많으면 부족합니다. 대부분 `Shadows: None`.
- **벤더 데모씬 사본(`DemoScene_LeeTest.unity`)은 부품 창고로만 씁니다.** 그 안에서 작업하거나 커밋하지 마십시오.
- **라이트맵 재베이크는 반드시 메뉴 「NightDuty/아트/라이트맵 재베이크 (창 광원 켜고 굽고 되돌림)」로.** 그냥 Generate Lighting을 누르면 평소 꺼 둔 창 광원(`WindowLights_<방>`) 없이 구워져 씬이 어두워집니다. 오래 걸리니 자리를 비울 때 돌립니다.
- 베이크 품질은 시험값(해상도 10 · 간접 128 · 직접 16 · 바운스 2)입니다. 룩을 확정할 때 원래 값(28 · 512 · 32 · 3)으로 되돌려 다시 굽습니다(`Assets/2. Art/01 Scene/Art_DemoSceneSettings.lighting`).
- 플레이어 카메라의 오클루전 컬링은 꺼 두었습니다(벤더 벽 키트의 빈 L자 Occluder가 화면을 지움). 구운 데이터는 남아 있어 체크박스로 되돌릴 수 있습니다.
- 벤더 셰이더를 URP 17로 옮길 때: `InputData inputData = (InputData)0;` + `positionCS`·`normalizedScreenSpaceUV` 채우기, `_CLUSTER_LIGHT_LOOP` 키워드 추가. 섀도마스크 키워드는 넣지 마십시오(`mixedBakeMode = IndirectOnly`). 예: `Assets/2. Art/Shaders/NL_MaskedPBR_URP17.shader`.

## 환경 필수 수정 (PC마다)

- **벤더 셰이더 수정 — 모든 PC에서 각자 해야 하며 커밋할 수 없습니다.**
   `Assets/NOT_Lonely/HQ_AbandonedSchool/Shaders/NOT_Lonely_LightRays.shader`에서 `uniform float4 _CameraDepthTexture_TexelSize;` **두 줄을 삭제**합니다.
   **증상:** `redefinition of '_CameraDepthTexture_TexelSize'`. `URP.unitypackage`를 다시 임포트하면 수정이 되돌아갑니다.
- `HQ_AbandonedSchool`은 함께 들어 있는 `URP.unitypackage`를 반드시 임포트해야 합니다.
- 압축 해제 시 백신이 `.cs`/`.unity` 파일을 격리한 사례가 있습니다. 벤더 폴더에 파일이 실제로 있는지 확인하십시오.
