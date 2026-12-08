# StoneSummoner — 로컬 Unity 작업

프로젝트 경로: `unity/StoneSummoner`  
Editor: **6000.3.30f1** (+ Android Build Support)

## 플레이 (웹 이식 · 이미지 UI)

1. Title → tap
2. 홈 섬 건물 아이콘: 소환진 / 강화진 / 파티 / 출정문 / 진액연못
3. 소환·파티·강화 탭에서 초상 WebP 사용 (`Assets/Art/Web` → `apps/web/public/art` 정션)
4. 출정 → 시나리오 스테이지 선택 (에너지 칩) → 전투 BG·배틀 스틸·스킬 아이콘
5. 착수 → ATB S1–S3 → 진문 → 결과

### 아트·데이터 동기화

Unity는 WebP를 스프라이트로 안 읽으므로 PNG로 변환해 `Assets/Art`에 둔다.

```bat
node scripts/unity-export-data.mjs
node scripts/unity-sync-art.mjs
```

- 데이터: `Assets/Resources/Data/monsters.json` (375) · `stages.json` (91)
- 아트: Hub / UI Res / Battle BG + 큐레이션 몬스터 PNG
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
