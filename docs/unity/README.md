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

## 로컬에서 열기

1. [Unity Hub](https://unity.com/download) + Editor **6000.3.30f1** + **Android Build Support**
2. Hub → **Open** → 리포의 `unity/StoneSummoner`
3. Personal 라이선스 활성화 후 SampleScene 확인
4. (선택) `Assets/Scripts/Core/GameBootstrap`를 씬에 붙여 부트 로그 확인

## Cloud Agent / Linux CLI

이 환경에는 Editor `6000.3.30f1`과 Android 모듈이 설치되어 있다.

```bash
export PATH="$HOME/.local/bin:$PATH"
unity auth login --insecure-storage
unity license activate --personal --accept-eula
unity terms accept   # Editor Software Terms 수락 후
unity open /workspace/unity/StoneSummoner
```

라이선스가 없으면 Editor가 exit 198로 즉시 종료한다.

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
