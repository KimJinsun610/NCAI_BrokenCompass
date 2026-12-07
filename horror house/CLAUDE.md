# CLAUDE.md

이 파일은 이 저장소에서 코드를 다루는 Claude 세션을 위한 안내서입니다.
**답변·문서·코드 주석은 모두 한국어로 작성합니다.**

> 2026-11-19 정리: 3차~2026-11-13의 개정 기록(약 520KB)은 `../Docs/Claude outputs/CHANGELOG_야간근무.md`로 옮겼습니다.
> 옛 24장 카드·옛 조우 8장면·옛 역설 연출기 등 2026-10-03에 폐기한 체계의 설명도 이 파일에서 뺐습니다(필요하면 CHANGELOG와 git 이력).
> **이 파일에는 현행 규약만 둡니다. 변경 경위·시뮬 결과·QA 내역은 CHANGELOG에 적습니다(§11.2).**

---

## 1. 프로젝트

**야간근무 (Night Duty).** 폐교를 배경으로 한 1인칭 **규칙 준수 공포게임**입니다. 나폴리탄 괴담을 참조합니다.
플레이어는 야간 경비로서 태블릿에 실리는 근무수칙과 점검·근무 지시를 따르며 학교를 순찰합니다.
**1회차는 근무 5일, 하루는 인게임 00:00~04:00입니다. 04:00이 되면 점검·조우 완료와 무관하게 그 자리에서 근무가 끝납니다.**
**수칙을 어기면 감각축(청각·조도·배치)이 오르고, 그중 하나라도 100에 도달하면 붙잡힘입니다.**
**수칙을 지키면 신뢰가 오르고, 신뢰가 높을수록 역설·변조가 늘어납니다.** 신뢰는 게임오버를 일으키지 않습니다.

- 엔진: Unity **6000.3.17f1** · URP **17.3** (Forward+) · New Input System 1.19
- 인원: 2인 개발 (시스템 / 클라이언트, §10)
- 작업 폴더 `G:\NCAI_BrokenCompass\horror house`가 **Unity 프로젝트 루트**이고, git 저장소 루트는 한 단계 위(`NCAI_BrokenCompass/`)입니다.
  저장소 루트에도 `Assets/` 폴더가 있지만 Unity 프로젝트가 아닙니다. 루트를 Unity로 열지 마십시오.
- 빌드·린트 도구는 없습니다. 검증은 Unity 에디터에서 합니다(§3).

### 1.1 문서 우선순위 — 충돌하면 위가 이깁니다

| 순위 | 문서 | 위치 | 역할 |
|---|---|---|---|
| **0** | **야간근무 최종 기획서 (2026-09-30 확정본)** | Claude Docs `ebc9e369-d2e8-491c-ba8a-7b071e56a19e` (예전 초안 `1c5c811a-…`는 쓰지 않음). 팀 공유용 변경 요약은 「야간근무 기획 변경 공유」 `594ee326-e338-422c-a381-74a9492e3f3c` | **최상위 정본.** 수칙·태블릿 문구, 점검, 구간·델타·경고·재시작, 역설·변조. 이후 사용자(민·김진선님) 결정은 CHANGELOG에 있고 기획서보다 나중 것이 이깁니다 |
| 1 | `HANDOFF_야간근무_인수인계.md` | `../Docs/Claude outputs/` | 결정·함정·진행 상황 인수인계서 |
| 2 | `CHANGELOG_야간근무.md` | `../Docs/Claude outputs/` | 개정 기록(차수별 결정·사유·시뮬·QA). 위가 최신 |
| 3 | 이 파일 | `horror house/CLAUDE.md` | 작업 규약 요약 |
| 4 | `형상관리_매뉴얼.md` | `../Docs/` | git/LFS 운영 규칙 |
| — | `게임플로우_작업내역_설정가이드.md` | `../Docs/Claude outputs/` | 진선님 게임 흐름(Main→Loading→Play→Result) 설정법 |

- 중간기획서(9/20)·`지침록 9.20V`·`지침록_개발명세반영본(9/12)`은 **옛 24장 카드용 정본**이었습니다. 새 체계에서는 참고하지 않습니다.
- **수칙 전문·델타·판정 상세·경계 숫자를 이 파일에 옮겨 적지 마십시오.** 사본이 어긋나면 어느 쪽이 맞는지 알 수 없습니다. 이 파일에는 「정본은 ○○」(기획서 절 또는 코드 위치)만 적습니다.
- 이미 내려진 결정은 다시 논의하지 않습니다. 바꿔야 한다면 **사용자에게 먼저 확인**받으십시오.

---

## 2. 확정 게임 규칙 요약

### 2.1 스코프

| 항목 | 확정값 |
|---|---|
| 회차 | **근무 5일** (`GameSession.FinalDay = 5`) |
| 근무 시간 | 인게임 **00:00~04:00**. 실시간 **1일차 15분 · 2일차 12분 30초 · 3일차부터 10분**(`NightClock.RealSecondsPerNightFor(day)`). 시작 지점은 **경비실**. 04:00 자동 종료, 종료 요청·경비실 복귀 없음. 모든 지시를 마치면 경비실 전화로 조기 퇴근(`CanEndShiftEarly`) |
| 공간 | **6곳**: 복도 · 교실(1-1/1-3) · 과학실 · 화장실 · 도서관 · 경비실 (`SpaceId`) |
| 수칙 | 기획서의 새 수칙(H·C·S·T·L·K·G 계열). 편성은 `ProgramDirector` → `FinalRuleBook`. 1일차에는 가짜 수칙 2줄이 섞임(`FakeRuleCatalog`) |
| 지시 | 점검 지시(`InspectionDispatcher`) + 근무 지시 W계열(`DutyDispatcher`), 태블릿 메시지로 한 통에 한 항목 |
| 조우 | **고정 날짜 편성**(`ProgramDirector.FixedSchedule` → `FixedEncounters`, 축 구간으로 뽑지 않음 · 의도한 날 반드시 목격). 시점 `TensionDirector`(순서대로, 클라이맥스는 창 C) · 실행 `DirectionStage`. 날짜표는 인수인계서 §3 |
| 역설·변조 | `ParadoxPlanner`·`ParadoxRun`·`UnavoidableRun` (10단계) |

### 2.2 네 개의 축

- **생존 수치**(`FearAxisSystem`): 0~100. **붙잡힘에만** 씁니다. 오르는 것은 위반·실패, **내려가는 것은 정확한 보고·지시 완료·밤 재시작**뿐입니다. 감쇠·상시 증가는 없습니다.
- **연출 구간**(`BandResolver`): max(도달 구간, 일차 하한). **절대 내려가지 않습니다**(래칫). 월드 연출·편성·역설 상한은 모두 `BandResolver.Shown`을 읽습니다. 연출 도달값을 내리는 유일한 길은 재시작·결근의 `RestoreReached`입니다.
- 수치는 **`Deltas`(`Scripts/Core/Deltas.cs`) 한 곳**에 있습니다. 정본 표는 기획서.
- **처벌·04:00 정산·판정 정지 중 델타는 95에서 멈춥니다**(`Deltas.SoftCap`).
- **청각·조도·배치 중 하나가 100이면 종료 잠금**입니다. 원인 축·소스·공간을 기록하고 `EventBus.Captured`를 **한 번만** 보냅니다. 그 뒤의 델타·판정·문자·조우·정산은 모두 중단합니다. **신뢰 100은 종료 잠금이 아닙니다**(`FearAxisSystem.IsTerminal`).
- 벌칙 축 = 원인 축: 경고는 축별로 세고(`NightRun._warnByAxis`), 처벌은 가장 많이 쌓인 축(`PunishmentAxis()`)에 붙습니다.
- **신뢰는 월드에 그리지 않습니다.** 역설·변조 편성의 입력으로만 씁니다.

### 2.3 구간(Band)

- 감각 축 경계는 **`Bands.cs`의 `LowerBounds`**, 신뢰 전용 경계는 **`TrustLowerBounds`** 한 곳에만 있습니다. if 사슬로 흩뿌리지 말고 이 파일에도 숫자를 옮겨 적지 마십시오.
- **`value / 20` 같은 균등 분할 계산을 하지 마십시오.** 반드시 `Bands.Of`·`Bands.OfTrust`·`Bands.OfAxis`를 씁니다.
- **Band3·Band4가 좁은 것은 의도입니다.** 붙잡히기 직전 구간이 길면 긴장이 풀립니다. 90~99 표현이 엔딩 직전 경고를 맡고, 별도 경고 시스템은 추가하지 않습니다.
- **연출은 `Bands.Of`가 아니라 `BandResolver`의 연출 구간을 봅니다.** `Bands.Of`는 원시 표일 뿐입니다.

### 2.4 일차 하한 — 「잘할수록 아무 일도 안 일어남」을 막는 장치

- `DayFloor`가 근무일마다 **연출 구간의 바닥**을 정합니다. 곡선은 **`DayFloor.cs`의 `Floors` 배열 한 곳**입니다. **생존 수치는 올리지 않고, 신뢰는 대상이 아닙니다.**
- **반드시 덱을 짜기 전에 겁니다** — `NightRun.BeginNight`이 `SetDayFloor`를 편성보다 먼저 부릅니다.
- **Band4는 하한으로 주지 않습니다.** 그 구간은 「당신이 어겨서 여기까지 왔다」는 뜻으로 남깁니다. 곡선이 줄지 않고 Band4에 닿지 않는지는 `DesignInvariantTests`가 지킵니다.

### 2.5 조도

- 조도 톤은 `IlluminanceToneSO`(`Resources/IlluminanceTone.asset`)가 한 곳에서 관리합니다. 공간별로 복사하지 마십시오.
- 구간 3부터 공간의 켜진 천장 등 일부가 붉어지거나 깜빡입니다(`IlluminanceTint.AccentFrom` · `IlluminanceMap.PlanAccents`). 꺼진 등·조우가 물들인 등·C4 초록 등은 건드리지 않습니다.
- 판정은 축 값과 구간으로만 합니다. 화면 픽셀 색을 재지 않습니다.

### 2.6 판정 입력의 공통 원칙

- **응시**: 카메라 중앙의 **첫 가시 충돌체**. 벽·닫힌 문을 관통해 세지 않습니다. 대상이 바뀌거나 가려지면 연속 시간은 0. 프레임레이트와 무관한 고정 간격 누적(`.claude/rules/signals-sensors.md`).
- **근접**: 발밑 기준점과 바닥 기준점의 **수평 거리**.
- **공간 경계**: 문 상태가 아니라 발밑 기준점의 진입·이탈. 경계 위에서는 직전 공간 유지.
- **문**: 명령 수락과 닫힘 완료를 별도 신호로, 조작 출처(`ActionSource.Player`/`Direction`)를 구분합니다(`.claude/rules/door-interaction.md`).
- 수치(시간·거리)는 코드에 박지 말고 `SensingRules`·데이터(SO)에 둡니다.
- **새 조작을 요구하는 콘텐츠는 구현하지 말고 기획에 되돌리십시오.** 조작: 마우스 룩 + WASD, E 상호작용, 좌클릭 손전등, 우클릭 태블릿, Tab 메시지/수칙 전환, R 배터리, Esc 일시정지.

### 2.7 설계 금기 — 선의로 어기기 쉽습니다

- **플레이 중 축·델타·위반 팝업이나 게이지를 표시하지 마십시오.** 플레이어는 자기가 어겼다는 사실을 모른 채 환경이 변하는 것만 봐야 합니다. 결과창에도 수치는 없고 「어김 / 지시를 따름」 같은 **말**만 드러납니다.
- **태블릿에는 수칙 본문만 노출합니다.** 판정 상세는 제작자용입니다.
- **수칙 본문이 요구한 행동만 채점합니다.** 괴담의 이유나 설명은 판정 조건이 아닙니다.
- 보지 않으려는 플레이에 **강제 시선이나 체류 즉사를 추가하지 마십시오.**
- **화장실에 거울·플레이어 반사를 쓰지 마십시오.**
- **수칙을 성립시키려고 연출을 강제하지 마십시오.** 단서가 실제로 제시되지 않았으면 판정을 시작하지 않습니다(미판정, 델타 0).
- 수칙·지시·문자의 문구·목적지를 Claude가 지어내거나 바꾸지 마십시오. 문구는 사용자가 정합니다.
- 태블릿 폰트·디자인을 신뢰에 따라 왜곡하지 마십시오(폐기된 안).
- **새 범용 규칙 엔진이나 대규모 구조 개편을 하지 마십시오.** 팀의 현재 데이터 구조에 연결합니다.

---

## 3. Unity 에디터와 작업하기

### 3.1 연결

이 프로젝트에는 `com.unity.pipeline`이 설치되어 있어, 실행 중인 에디터를 **Unity CLI** 또는 **Unity MCP**로 직접 조작할 수 있습니다.

```powershell
unity status        # 에디터 인스턴스가 "ready"인지 확인
unity command console_status   # 컴파일 실패 여부와 콘솔 카운트
```

- MCP 서버는 `unity.exe mcp --project-path <이 폴더>`로 등록합니다(Claude 데스크탑 앱은 `claude_desktop_config.json`, Claude Code는 `claude mcp add` 또는 `.mcp.json`).
- **작업 전에 에디터가 `ready`인지 먼저 확인하십시오.** 에디터가 닫혀 있으면 사용자에게 Unity Hub로 열어 달라고 요청합니다.
- **`com.unity.pipeline`은 `Packages/manifest.json`에 있어야 합니다.** 병합 때 빠질 수 있습니다. MCP 서버가 에디터보다 먼저 켜지면 도구가 0개로 보입니다 → 에디터를 띄운 뒤 MCP를 다시 연결합니다(데스크탑 앱은 재시작, Claude Code는 `/mcp`).
- 에디터 창이 뒤에 있으면 컴파일·패키지 해석·플레이 틱이 멈춥니다 → `editor_focus`(사용자에게 알리고) 또는 사용자에게 창을 앞으로 가져와 달라고 요청.
- **모달 대화상자가 뜨면 명령이 멈춥니다.** 확인 대화상자를 띄우는 메뉴를 MCP로 실행하지 마십시오.
- **연결이 안 되는데 에디터는 켜져 있다면 Safe Mode(컴파일 에러)를 먼저 의심하십시오.**
- `Library/Pipeline/.unity-pipeline-port`에는 인증 토큰이 들어 있습니다. **내용을 출력하거나 공유하지 마십시오.**
- `eval`, `run_script`는 임의 코드 실행입니다. 읽기 목적 외에는 사용자 확인 후 쓰십시오.

### 3.2 씬·에셋 수정 규칙

- **에디터가 연결되어 있으면 `.unity` / `.prefab` / `.asset` YAML을 직접 편집하지 마십시오.** 에디터 명령(`set_component_properties`, `save_scene` 등)을 씁니다. 에디터가 없을 때만 파일을 직접 고치고, 그 사실을 명시합니다.
- 씬·프리팹 수정 전에는 **LFS 잠금** 확인을 사용자에게 요청합니다(§9).
- `switch_build_target`, `clear_baked_lighting`, `delete_asset`, `package_add/remove`, `set_*_settings`처럼 되돌리기 어려운 명령은 **사용자 확인 후** 실행합니다.

### 3.3 검증

1. 코드 수정 후 `recompile` → `recompile_status` → `console_status`로 **컴파일 에러 0**을 확인합니다.
2. `run_tests`로 EditMode 테스트를 돌립니다. **전체 실행은 `async_tests: true`** — 동기 실행이 에디터를 멈춘 적이 있습니다. 기준 개수는 적어 두지 않습니다. **직전 실행 결과와 비교**하고, 실패가 이번 변경과 무관하면 그렇다고 보고합니다.
3. **테스트 전에 씬을 저장하십시오.** 열린 씬이 수정된 채로 테스트를 돌리면 「씬 저장?」 대화상자로 에디터가 멈춥니다. 저장할 수 없으면 리플렉션으로 해당 시험만 실행합니다.
4. 플레이 모드 확인은 근무 씬 `Assets/0. Main/01 Scene/PlayScene.unity`에서 합니다. **개발자 모드(`-` 키, `DevModePanel`)**로 축·시계·조우·수칙 단서·점검을 조작합니다(④ 조우 탭 [그 시각·자리로]·[흐름 확인], ⑥ 수칙 탭 [이동]·[단서], ⑦ 점검 탭 [이동]·[정상]·[이상], ② 시간 탭 [잠긴 문 무시]·[모든 문 열기]).
5. 플레이 중에는 `set_component_properties`가 안 됩니다 → `eval`. `FindAnyObjectByType`는 DontSave 오브젝트를 찾지 못합니다.
6. 병합 후 빌드 씬 목록이 옛것이면 Unity를 재시작합니다(**재시작 전에 저장하지 마십시오**).
7. 조도 연출은 **Game 뷰**로 확인합니다(Scene 뷰가 초록색이면 디버그 드로우 모드입니다).
8. `capture_game_view save_path`는 `Assets/` 기준 경로입니다 — 검수 캡처를 프로젝트 안에 남기지 마십시오.

---

## 4. 코드 구조

### 4.1 어셈블리 — 의존은 단방향

```
Assets/_Game/
├── Scripts/        NightDuty.Core.asmdef (references: [InstructionDT]) — 판정 · 수치 · 편성. Tests·Editor에 InternalsVisibleTo
│                   Data/ — RuleSO(태블릿 표시 전용) · NightDeckTableSO(빈 폴백, 진선님 TabletDocument가 읽음)
│                   Core · Data · Rules · FinalRules · Program · Paradox · Inspection · Duty · Direction(NightRun partial들, Tension/) · Stats · Editor
├── Tests/EditMode/ NightDuty.Tests.EditMode.asmdef
├── Resources/      런타임 설정 SO · 대역 모델 (DoorPolicy · CctvConfig · AmbienceConfig · DirectionSounds · IlluminanceTone · StandIns/ …)
└── Flow/           asmdef 없음 → Assembly-CSharp. 씬과 코어를 잇는 구동기(NightRunDriver · TabletBridge · FlowAutoInstall …)
                    Sensors · Interaction · Cctv · Ambience · Audio · Direction · Capture · Finale · Presentation · Player · Editor(DirectionSoundTableBuilder 등)
```

- **`NightDuty.Core`는 연출을 참조하지 않습니다.** 축이 바뀌면 Core는 이벤트만 올리고, 무엇을 그릴지는 Flow가 정합니다. **asmdef에 참조를 추가해 우회하지 마십시오.**
- 새 파일의 자리는 「고르는 것(Direction·Program) / 판단하는 것(FinalRules·Inspection) / 숫자를 올리는 것(Stats) / 그리는 것(Flow)」으로 정합니다.
- 진선님 코드(GameFlow·Result·HUD)는 개인 폴더의 `Assembly-CSharp`에 있습니다.
- 지금 메뉴는 `야간근무 ▸`입니다.

### 4.2 판정 흐름

```
센서·문·연출 ──JudgeSignal──▶ NightRun.Send / Tick
                                   ├▶ FinalRuleBook (그날 수칙 판정) ── 위반/위협/준수 ─▶ FearAxisSystem.Apply
                                   ├▶ TensionDirector (조우·수칙 단서·가짜 놀람 시점) ─▶ EventBus.DirectionEmitted ─▶ DirectionStage
                                   └▶ InspectionBoard (점검 보고·정산)
FearAxisSystem ─▶ BandResolver (래칫 · 일차 하한) ─▶ EventBus.BandChanged / BandProgress
NightRun.RequestEndNight ─▶ 수칙·점검 정산 ─▶ DaySummary ─▶ EventBus.DayEnded ─▶ PlayResultRouter ─▶ Result 씬
포획 ─▶ EventBus.Captured(axis) 1회 ─▶ CaptureDirector ─▶ RestartAfterCapture (결근이면 DayEnded)
```

- 역설 문자는 `NightRun.Paradox`가 보냅니다. 통로는 `EventBus.MessageSent` → `TabletBridge`.
- **`RequestEndNight` 수락 조건은 만들지 않습니다.** 04:00 무조건 종료(조기 퇴근은 `CanEndShiftEarly`).
- 구동기(`NightRunDriver`)는 씬에 놓지 않아도 자동 생성됩니다. 판정 시간은 `Tick(Time.deltaTime)` 실제 초 — 배속을 곱하지 않습니다. 실시간↔게임 분 환산은 **그날 배속**(`NightClock.…For(day)`)으로 합니다.
- 재시작으로 되돌릴 상태는 `ISnapshotable`로 스냅샷에 넣습니다(밤 시작 / 체크포인트 02:16).

### 4.3 핵심 API

- 진입점은 `NightRun`(`StartNewRun`·`BeginNight`·`Tick`·`Send`·`RequestEndNight`·`RestartAfterCapture`, 디버그 `Debug*`)과 `EventBus`(`ClearAll()`)입니다. 재시작·경고·스냅샷 수치는 `RestartPolicy` 한 곳. 세부 시그니처는 코드를 직접 읽으십시오.

### 4.6 코드에 남은 호환 흔적 — 새 코드에서 쓰지 마십시오

| 위치 | 현재 | 조치 |
|---|---|---|
| `DaySummary.ImprintAxis`, `Conflicts*` | 호환용(null/0), 진선님 `ResultController`가 읽음 | 연결 작업 때 함께 제거 |
| `AxisCritical(FearAxis)` | 옛 사망 통로 — `Captured` 구독자가 없을 때만 | 새 코드는 `Captured`를 구독 |
| 진선님 `FakeDayData` 신뢰 100 표시 | 신뢰 포획 경로 없음 | 연결 작업 때 정리 |

- 2026-10-03 폐기한 것(옛 24장 카드·카드 빌더·`DayDirector`·`RuleBook`/`RuleWatcher`/`JudgeWorld`·옛 `EncounterDirector`·옛 `ParadoxDirector`·`AnomalyCueDirector`·`ProximityProbe`·`BandTableSO`·`DayBriefText`·런타임 하네스·F3 콘솔)는 **되살리지 마십시오.**

### 4.7 기획 데이터 테이블(DT)

- 옮긴 값은 `static X => DesignData.Setting(390xxx);   // DT 390xxx 이름` 형태입니다. **숫자를 코드에 다시 적지 말고 xlsx를 고칩니다.** CSV·`*.g.cs`는 손으로 고치지 않습니다(다음 내보내기가 덮어씀).
- 원본·내보내기·어셈블리·`DesignData` API·테스트는 `.claude/rules/design-data.md`.

---

## 5. 구현 규칙과 함정

### 5.1 C#과 어셈블리

1. **C# 9까지만** 씁니다. file-scoped namespace, `record`, `global using`은 **금지**입니다.
2. **`Assets/NOT_Lonely/`의 스크립트를 `_Game` 코드에서 참조하지 마십시오.** 벤더 폴더는 gitignore라 없는 팀원의 빌드가 깨집니다. 프리팹·모델·머티리얼은 GUID 참조 가능.
3. `Editor` 어셈블리는 `Assembly-CSharp`을 참조할 수 없습니다. 필요하면 `Type.GetType("이름, Assembly-CSharp")`.
4. `.csproj`는 `.cs`가 하나 이상 있는 어셈블리에만 생성됩니다.

### 5.2 이벤트와 컴포넌트

5. **`from == to`인 `BandChanged`가 옵니다**(전체 재방송). **연출은 멱등해야 합니다.**
6. **`OnDisable`에서 `EventBus` 구독을 반드시 해제**하십시오. static이라 씬을 바꿔도 살아 있습니다.
7. **`EventBus.ClearAll()` + `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`은 죽은 코드가 아닙니다.** 도메인 리로드를 끄면 구독이 살아남아 중복 발화합니다.
8. `AddComponent` 직후 `OnEnable`이 즉시 실행됩니다. 필드를 채우기 **전**이므로 초기화를 `OnEnable`에만 의존하지 마십시오.
9. 조명 intensity에 배수를 곱할 때는 **원본 값을 따로 보관**하십시오(설치 때 값 기준). 현재 값에 곱하면 지수적으로 어두워집니다.
10. 플레이 직후에는 `NightRunDriver.OnDestroy`가 정적 스위치를 되돌렸는지(`NightRun.ProgramEnabled == false`) 확인합니다.
11. 선형 색 공간입니다. 눈에 보일 UI 불투명도를 CanvasGroup 알파에 그대로 넣지 말고 `Mathf.GammaToLinearSpace`로 바꿉니다.

### 5.3 판정·연출 구현

12. **시야 밖 판정에 `OnBecameInvisible()`을 쓰지 마십시오.** 씬·그림자 카메라에도 반응합니다. 프러스텀(`GeometryUtility.TestPlanesAABB`) + `Physics.Linecast` 가림 + N프레임 연속 비가시를 조합합니다.
13. 식별 타이머와 금지 응시 타이머는 분리합니다.
14. 연출 구간은 내려가지 않습니다(래칫). 히스테리시스는 없습니다.
15. **런타임에 만든 오브젝트에 `HideFlags.DontSave`를 붙이지 마십시오.** 씬이 내려갈 때 파괴를 면해 에디터에 쌓입니다. 잔재는 `Resources.FindObjectsOfTypeAll<GameObject>()`로 찾아 지웁니다.

---

## 6. 폴더 구조

- `Assets/_Game/` — **팀의 실제 게임 콘텐츠.** 전부 git 추적. 벤더 프리팹은 원본을 수정하지 말고 `Assets/_Game/Prefabs/`에 **Prefab Variant**를 만듭니다.
- `Assets/0. Main/` — **공통 작업 폴더.** 흐름 씬 `01 Scene/{Main,Loading,Play,Result,Contract}Scene`과 `06 Data/`.
- 개인 폴더 `Assets/3.1. Programmer_lee/`(Lee), `Assets/3.2 Programmer_Kim/`(진선님). 표기가 불일치하니(`3.1.` 뒤 점, `3.2` 뒤 없음) **경로를 하드코딩하지 마십시오.** `3.2 Programmer_Kim`은 브랜치명(`Programmer_Jinsun`)과 다릅니다. 개인 폴더는 일회성 실험 전용 — 공유 코드는 처음부터 `_Game`에(나중에 옮기면 참조가 깨집니다).
- `Assets/1. Design/`, `Assets/2. Art/` — 기획·아트 팀 폴더. `Assets/NOT_Lonely/` — 서드파티, **gitignore 대상**, 팀원마다 같은 버전을 로컬에 설치.
- `../Docs/` — `형상관리_매뉴얼.md`, `Claude outputs/`(인수인계서·CHANGELOG·QA 리포트).

---

## 7. 씬 · 라이팅 · 환경

- **라이팅·베이크·벤더 셰이더·조도 라이트를 다루기 전에는 `.claude/rules/scene-lighting.md`를 먼저 읽으십시오.** MCP로만 작업하면 자동으로 불러오지 않습니다.
- 콘솔의 알려진 경고(무시해도 됨): `Account API did not become accessible...`, 결과창→PlayScene 전환마다 「referenced script missing」 1개, `1. Design` `SuccessEndingSequence` 컴파일 경고 2개.
- `redefinition of '_CameraDepthTexture_TexelSize'` 오류는 PC별 벤더 셰이더 수정이 빠진 것입니다(같은 파일 「환경 필수 수정」).

---

## 9. Git / LFS

자세한 내용은 `../Docs/형상관리_매뉴얼.md`를 따릅니다.

- **git은 사용자가 직접 합니다. Claude는 git 명령(status·log·커밋·병합·stash·lfs lock 등)을 실행하지 않습니다.** git 상태가 필요하면 사용자에게 묻습니다. **커밋 메시지는 사용자가 「내가 커밋할게」라고 할 때만, 지난 커밋 메시지 이후의 변경 전체를 하나로 묶어 제공합니다.** 작업 보고 끝에 매번 붙이지 않습니다.
- **씬·프리팹 수정 전에 잠금 확인을 사용자에게 요청합니다.** `.unity`와 `.prefab`은 LFS 잠금 대상입니다.
- **`Assets/NOT_Lonely/`는 gitignore입니다.** Git 클라이언트의 "Discard All"이 이 폴더를 통째로 삭제할 수 있습니다.
- 대용량 바이너리는 `.gitattributes`에 따라 LFS로 추적합니다. LFS를 우회하거나 `.gitattributes`를 개인적으로 수정하지 마십시오.
- `Library/`, `Temp/`, `obj/`, `Build/`, `Logs/`, `UserSettings/`, 프로젝트 루트의 `Claude outputs/`는 커밋 대상이 아닙니다.
- 커밋 프리픽스: `feat:` · `fix:` · `art:` · `chore:` · `docs:`. 메시지는 **Summary(50자 내외) + Description**, 파일 목록보다 **왜 이렇게 했는지**와 **실수하기 쉬운 점**을 적습니다.

---

## 10. 사람과 브랜치

> **이 세션에서 말을 거는 사람은 「이성현(Lee)」이고, 「민」은 같은 사람의 호칭입니다.**
> 문서·보고에서 **「민이 ○○한다」처럼 3인칭으로 쓰지 마십시오.** 씬 작업도 본인이 직접 합니다.
> 김진선님 요청으로 작업하는 경우도 있습니다 — 요청자를 CHANGELOG에 적습니다.

| 사람 | 역할 | 브랜치 | 개인 폴더 |
|---|---|---|---|
| 이성현 (Lee, 「민」) | **시스템** — 판정 · 수치 · 편성 · 시스템 통합 · 플레이어 센서 · `PlayScene` 판정 관련 씬 작업 | `Programmer_Lee` | `Assets/3.1. Programmer_lee/` |
| 김진선 (Kim) | **클라이언트** — 통일 씬, 태블릿 UI · HUD · 결과창 · 공간 연출 · 오디오, 기획 가이드. 씬 잠금을 가장 자주 잡습니다 | `Programmer_Jinsun` | `Assets/3.2 Programmer_Kim/` |

- 원격 브랜치: `main`, `Programmer_Lee`, `Programmer_Jinsun`, `hyunuung`, `Art`. 개인 브랜치에서 작업한 뒤 `main`에 병합합니다.
- 공간 레이아웃이나 대상 서수(「세 번째 칸」 등)를 바꾸면 수칙의 의미가 바뀝니다. 시스템 담당에게 알리십시오.

---

## 11. 작업 방식

### 11.1 세션 시작 절차

1. 이 파일 → 필요하면 인수인계서 · CHANGELOG 맨 위 몇 항목 · 최종 기획서의 해당 절.
2. Unity 연결 확인: `editor_status`(ready) → `console_status`(에러 0) → EditMode 테스트(직전 결과와 비교).
3. git 상태는 **사용자에게 묻습니다.**
4. 다음 작업은 사용자 확인 후 착수합니다.

### 11.2 원칙

- 작업을 맡기면 **끝까지 해 주기를 기대**합니다. 단, 파괴적이거나 되돌릴 수 없는 작업은 먼저 확인합니다.
- **재지 않은 것을 적지 마십시오.** 수치·상태·개수를 적기 전에 에디터·코드에서 읽어 확인합니다(`eval`로 상수·에셋·씬 조회). 「있다/없다/끝났다」는 특히 위험하니 실측 날짜를 함께 적습니다. `enumValueIndex`는 열거자 값이 아니라 순번입니다.
- **문서 갱신 규칙(2026-11-19 개정):**
  1. **변경 경위·시뮬 결과·QA 내역·사용자 요청 원문은 `../Docs/Claude outputs/CHANGELOG_야간근무.md` 맨 위에 추가합니다.** 이 파일 머리말에 개정 블록을 쌓지 않습니다.
  2. **이 파일은 규약·함정·정본 위치가 바뀔 때만 해당 절을 고칩니다.** 영역별 함정은 해당 `.claude/rules/` 파일을 고칩니다(§11.4). 폐기한 것은 지우고, 되살리면 안 되는 이름만 §4.6에 한 줄로 남깁니다.
  3. 코드 상수(경계·델타·시간)는 옮겨 적지 말고 정본 위치만 적습니다.
- 작업이 끝나면 인수인계서의 진행 상황·다음 작업을 갱신합니다.
- 설계 산출물은 `../Docs/Claude outputs/`에 markdown으로 둡니다.
- 병렬 에이전트를 쓸 때는 **공유 타입 시그니처를 모든 프롬프트에 똑같이 넣고** 「자기 것만 정의하라」고 지시합니다. 에디터·디바이스 반영은 **메인 세션 한 곳에서만** 합니다.
- 경로는 PC·세션마다 다를 수 있습니다. 절대경로를 하드코딩하지 마십시오.
- **기기 파일 전송(Claude 데스크탑 앱 원격 세션에서만 — Claude Code는 파일을 직접 고칩니다):** 기기 셸이 없으면 스테이징/커밋으로 옮깁니다. 기기로 올릴 때는 매번 **새 `/mnt/user-data/outputs/<새 폴더>`** 에 준비하고, `expectedMtimeMs`를 쓰고, 올린 뒤 크기를 확인합니다.
- **IMGUI(디버그 패널):** 버튼 동작은 `Later(...)` 큐에 넣어 Update에서 실행, `GUI.matrix`는 finally에서 복구, 지원 안 되는 기호(✔✖⚠■) 금지.

### 11.3 코드 변경 원칙 (카파시 가이드라인 기반)

사소한 작업은 상식으로 판단하고, 그 밖에는 빠른 것보다 신중한 쪽을 택합니다.

1. **코딩 전에 생각하기** — 착수 전에 가정을 적어 보이고 확실하지 않으면 묻습니다. 해석이 여럿이면 몰래 고르지 말고 선택지를 보입니다(기획·문구·확정 결정은 §1.1·§2.7). 더 단순한 방법이 있으면 말하고, 필요하면 반대 의견을 냅니다. 모호한 점은 **착수 전에** 묻고, 착수한 뒤에는 끝까지 갑니다. 작업 중 새로 모호한 점이 생기면 멈추고 짚어 묻습니다.
2. **단순하게** — 요청 밖의 기능·설정값·확장점(새 SO 필드·인터페이스·베이스 클래스 포함), 한 곳에서만 쓰는 추상화, 일어날 수 없는 상황의 예외 처리를 넣지 않습니다(`DesignData`의 없는 ID 예외처럼 의도된 검사는 유지). 훨씬 짧게 쓸 수 있으면 다시 씁니다.
3. **필요한 곳만 고치기** — 주변 코드·주석·포맷을 「개선」하지 않고, 깨지지 않은 코드는 리팩터링하지 않으며, 기존 스타일을 따릅니다. 진선님 코드(`3.2 Programmer_Kim`)는 요청 범위만 고치고 보고에 이유를 적습니다. 관련 없는 죽은 코드는 언급만 하고(§4.6 호환 흔적은 표에 적힌 때에만 지움), 내 변경으로 안 쓰이게 된 using·필드·메서드만 지웁니다. **바뀐 모든 줄이 요청에 직접 이어져야 합니다.**
4. **검증 가능한 목표** — 판정·수치 버그와 새 판정·검증 로직은 실패하는 EditMode 테스트를 먼저 쓰고 통과시킵니다. 리팩터링은 전후 결과가 같은지 확인합니다(§3.3). 여러 단계 작업은 단계마다 확인 방법을 붙인 짧은 계획을 먼저 보이고, 완료 보고에 무엇으로 확인했는지 적습니다(§11.2).

### 11.4 영역별 규칙 (`.claude/rules/`)

특정 영역에서만 필요한 함정은 아래 파일에 있습니다. Claude Code는 해당 경로의 파일을 다룰 때 자동으로 불러옵니다. **원격 세션이거나 MCP로만 작업할 때는 해당 파일을 직접 읽으십시오.**

| 파일 | 내용 |
|---|---|
| `cctv-ambience.md` | 경비실 CCTV · 엠비언트(런타임 자동 설치) |
| `audio.md` | 소리 발주 · 키로 찾기 · 3D/2D |
| `door-interaction.md` | 문 상호작용 · 판정 출처 · DoorPolicy |
| `signals-sensors.md` | 신호 규칙(순서·대상 ID) · 센서 함정(누산기 · JudgeTarget · 손전등 · 재시작) |
| `design-data.md` | DT 원본 · 내보내기 · 어셈블리 · `DesignData` API · 테스트 |
| `scene-lighting.md` | 조도 라이트 · 베이크 · 벤더 셰이더 · PC별 환경 수정 |

---

## 12. 다음 작업과 미해결

- 진행 상황·다음 작업·결정 대기는 **인수인계서 §6**(2026-11-19 새로 씀)과 CHANGELOG 맨 위 항목을 봅니다. 이 파일에는 목록을 두지 않습니다(낡기 쉬움).
- 작업이 끝나면 인수인계서의 해당 절(현황·남은 일)도 고칩니다.
