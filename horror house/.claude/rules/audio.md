---
paths:
  - "Assets/_Game/Flow/Audio/**"
  - "Assets/_Game/Flow/Ambience/**"
  - "Assets/_Game/Flow/Editor/DirectionSoundTableBuilder*"
  - "Assets/_Game/Resources/DirectionSounds*"
  - "Assets/_Game/Tests/EditMode/SoundWiringTests*"
---

# 오디오

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

- 횟수 단서는 반드시 단발 클립으로 발주합니다(루프는 횟수를 셀 수 없음).
- 분위기 효과음은 수칙 단서 신호를 보내지 않습니다.
- **소리는 키로 찾습니다.** 코드는 `DirectionSoundTableSO.Find/FindExact(키)`, 키→파일은 `DirectionSoundTableBuilder.Map` 한 곳. 새 소리는 Map에 줄을 더하고 메뉴 「야간근무/연출/소리 표만 다시 만들기」. 코드에 키를 더하면 `SoundWiringTests.RequiredKeys`에도 더하십시오.
- **Resources 아래에 같은 이름(확장자만 다른) 소리를 두지 마십시오.** `Resources.Load`가 아무거나 고릅니다.
- 외부에서 나는 소리(문·단서)는 3D로 실제 위치에서 냅니다. 2D는 태블릿·몸·스팅어·앰비언스 바닥만.
