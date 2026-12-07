---
paths:
  - "Assets/DT/**"
  - "DesignData/**"
  - "Assets/Resources/DT/**"
  - "Assets/_Game/Scripts/Data/DesignData*"
  - "Assets/_Game/Tests/EditMode/DesignData*"
---

# 기획 데이터 테이블(DT) — 옮긴 값의 정본은 xlsx

> CLAUDE.md에서 분리(2026-12-07). Claude Code는 아래 경로의 파일을 다룰 때 자동으로 불러옵니다. 원격 세션이나 MCP로만 하는 작업이면 직접 읽으십시오.

- 원본 `DesignData/INSTRUCTION_DT_v6.xlsx`(기획 담당이 고침) → 메뉴 `Tools/DT/검사만` → `Tools/DT/내보내기` → `Assets/Resources/DT/*.csv` + `Assets/DT/Generated/*.g.cs`. **CSV·`*.g.cs`는 손으로 고치지 않습니다**(다음 내보내기가 덮어씀). 사용법은 `../Docs/INSTRUCTION_DT_v6_개발전달/docs/`(README·연결법·변경내역 — 크니 검색해서 읽기).
- 어셈블리: `Assets/DT/InstructionDT.asmdef`(런타임) · `Assets/DT/Editor/InstructionDT.Editor.asmdef`(내보내기). Core·Tests가 `InstructionDT`를 참조합니다(데이터 층 단방향 — Core→Flow 금지와 별개).
- 코드 진입점 `NightDuty.DesignData`(`Scripts/Data/DesignData.cs`): `Setting`·`SettingInt`·`SettingBool(id)`, `SegmentMinute`, `DayInts`. 플레이마다 다시 읽고, 에디터에서는 파일에서 바로 읽습니다. 없는 ID·빈칸은 예외입니다.
- 옮긴 값은 `static X => DesignData.Setting(390xxx);   // DT 390xxx 이름` 형태입니다. **숫자를 코드에 다시 적지 말고 xlsx를 고칩니다.** 상수가 필요한 자리(switch case·기본 인자·attribute)에는 DT 값을 못 쓰니 오버로드·if로 풉니다.
- 옮긴 범위·남은 범위는 인수인계서 §6. 아직 옮기지 않은 값은 코드가 정본입니다. DT 값과 최종 기획서가 다르면 사용자에게 확인합니다.
- `DesignDataTests`: 코드가 가리키는 설정 ID가 DT에 모두 있는지, DT를 바꾸면 코드가 따라가는지 확인합니다. 내보내기 뒤 EditMode를 돌리십시오.
