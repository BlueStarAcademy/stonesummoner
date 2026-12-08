# StoneSummoner — Unity 리메이크 작업 환경

기존 웹 클라이언트(`apps/web`, Capacitor)는 **참조용**으로 유지하고, 신규 클라이언트는 Unity로 다시 제작한다.

## 프로젝트

| 항목 | 값 |
|------|-----|
| 경로 | [`unity/StoneSummoner`](../../unity/StoneSummoner) |
| Editor | **6000.3.30f1** (LTS, changeset `2fdaaa454674`) |
| 템플릿 | URP 2D (`com.unity.template.2d-cross-platform`) |
| 타깃 | Google Play AAB (Android Build Support) |
| 어셈블리 | `StoneSummoner.Core` / `Combat` / `Board` / `Home` / `Data` / `Loop` / `UI` / `Net` |

## 로컬 PC에서 열기

1. [Unity Hub](https://unity.com/download) 설치 (Windows/macOS/Linux)
2. Hub에서 Editor **6000.3.30f1** + **Android Build Support** 설치
3. Hub → **Open** → 리포의 `unity/StoneSummoner`
4. Personal 라이선스 활성화 후 SampleScene 확인

## Cloud Agent (이 VM)

| 항목 | 경로 |
|------|------|
| Unity CLI | `~/.local/bin/unity` |
| Unity Hub AppImage | `~/Applications/UnityHub.AppImage` (4.0.2) |
| Editor | `~/Unity/Hub/Editor/6000.3.30f1` (+ Android) |

**Hub GUI는 이 클라우드 데스크톱에서 GPU surface 초기화에 실패**한다 (Hub 4 GPUI / Vulkan·GL).  
프로젝트 작업은 Hub 없이 CLI·Editor로 한다.

```bash
export PATH="$HOME/.local/bin:$PATH"
unity open /workspace/unity/StoneSummoner
```

Hub 바이너리만 다시 받을 때: `unity hub install`.

## 본인 PC (권장)

일상 작업은 **로컬 Unity Hub**를 쓴다.

1. https://unity.com/download 에서 Hub 설치
2. Editor **6000.3.30f1** + Android Build Support
3. Open → 클론한 리포의 `unity/StoneSummoner`

## 도메인 매핑 (웹 → Unity)

| 기존 패키지 | Unity |
|-------------|--------|
| `packages/combat` | `Assets/Scripts/Combat/` |
| `packages/board` | `Assets/Scripts/Board/` |
| `packages/home` | `Assets/Scripts/Home/` |
| `packages/data` | `Assets/Scripts/Data/` + ScriptableObjects |
| `packages/loop` | `Assets/Scripts/Loop/` |
| `apps/web` UI | `Assets/Scripts/UI/` + URP 2D |
| 서버 API | `Assets/Scripts/Net/` → 기존 Railway/Node API |

기획: [`docs/GDD.md`](../GDD.md)
