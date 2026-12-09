# StoneSummoner — 로컬 Unity 작업

프로젝트 경로: `unity/StoneSummoner`  
Editor: **6000.3.30f1** (+ Android Build Support)

## 플레이 (모바일 하늘섬)

1. 로그인(시작) → **패닝 가능한 하늘섬** (SW식 맵)
2. 건물 탭: 소환진·강화진·출정문·상점·연못·광맥·파티·소원·도장·영광·길드·융합
3. 하단 내비: 섬 / 소환 / 파티 / 강화 / 출정 — 시설은 soft overlay
4. 출정 → 시나리오 → 전투(BG·스틸·스킬) → 결과 → 섬 복귀

### 아트·데이터 동기화

Unity는 WebP를 스프라이트로 안 읽으므로 PNG로 변환해 **`Assets/Resources/Art`**에 둔다 (모바일 `Resources.Load`).

```bat
node scripts/unity-export-data.mjs
node scripts/unity-sync-art.mjs
```

- 데이터: `Assets/Resources/Data/monsters.json` (375) · `stages.json` (91)
- 아트: Home 섬 / Hub / UI Res / Battle BG + 큐레이션 몬스터 PNG
- 섬 맵: 드래그 패닝 + 핀치/휠 줌 (배경·건물 동일 스케일)
- 에디터 메뉴 **StoneSummoner/Reimport Art Sprites**

## 한 번에 열기

- 바탕화면 바로가기: **StoneSummoner Unity**
- `unity\open-project.cmd`
- Hub → Open → `unity/StoneSummoner`

## 이 PC에 구성된 것

| 항목 | 상태 |
|------|------|
| Unity CLI | `unity` (PATH) |
| Unity Hub | Store `Unity.UnityHub` 4.0.2 |
| Editor | `6000.3.30f1` + Android |
| 라이선스 | Personal |

도메인·아트: [`docs/unity/README.md`](../docs/unity/README.md) · [`docs/unity/art-bible.md`](../docs/unity/art-bible.md)
