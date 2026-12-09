using StoneSummoner.Combat;
using StoneSummoner.Core;
using StoneSummoner.Data;
using StoneSummoner.Home;
using UnityEngine;

namespace StoneSummoner.Loop
{
    public sealed class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }

        public IslandState Island { get; private set; }
        public BattleRuntime Battle { get; private set; }
        public StageDefDto CurrentStage { get; private set; }
        public int CurrentStageIndex { get; private set; } = -1;
        public int LastBattleCaptures { get; private set; }
        public string StatusMessage { get; set; } = "";

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            MonsterCatalog.Ensure();
            StageCatalog.Ensure();
            Island = new IslandState();
        }

        public void BeginBattle(string stageId = null)
        {
            Island.TickProduction();
            var party = Island.Roster.PartyMonsters();
            if (party.Count == 0)
            {
                StatusMessage = "파티가 비어 있습니다";
                return;
            }

            StageDefDto stage = null;
            var stageIndex = -1;
            if (!string.IsNullOrEmpty(stageId))
            {
                var all = StageCatalog.All;
                for (var i = 0; i < all.Count; i++)
                {
                    if (all[i].id != stageId) continue;
                    stage = all[i];
                    stageIndex = i;
                    break;
                }
            }
            else if (StageCatalog.All.Count > 0)
            {
                stageIndex = Mathf.Clamp(Island.ClearedStageIndex + 1, 0, StageCatalog.All.Count - 1);
                stage = StageCatalog.All[stageIndex];
            }

            if (stage != null && !Island.IsStageUnlocked(stageIndex))
            {
                StatusMessage = "아직 해금되지 않은 스테이지";
                return;
            }

            var energy = stage?.energy ?? 5;
            if (!Island.SpendEnergy(energy))
            {
                StatusMessage = "에너지가 부족합니다";
                return;
            }

            CurrentStage = stage;
            CurrentStageIndex = stageIndex;
            StatusMessage = "";
            Battle = new BattleRuntime(
                party,
                stage?.boardSize ?? 5,
                stage?.enemies,
                stage?.enemyLevel ?? 1,
                stage?.battleBg ?? "map-01");
            LastBattleCaptures = 0;
            Battle.Changed += OnBattleChanged;
            GameLoop.Instance.StartBattle();
        }

        void OnBattleChanged()
        {
            if (Battle == null || !Battle.Finished) return;
            LastBattleCaptures = Battle.AllyCaptures;
            Island.GrantBattleReward(Battle.AllyWon, Battle.AllyCaptures, CurrentStageIndex);
            if (Battle.AllyWon) GameLoop.Instance.Win();
            else GameLoop.Instance.Lose();
        }

        public void ReturnHome()
        {
            if (Battle != null) Battle.Changed -= OnBattleChanged;
            Battle = null;
            CurrentStage = null;
            GameLoop.Instance.GoHome();
        }

        public void RestartBattleFromResult()
        {
            var id = CurrentStage?.id;
            ReturnHome();
            BeginBattle(id);
        }

        public string TrySummon()
        {
            var m = Island.Summon();
            if (m == null) return "스크롤이 필요합니다";
            return $"{m.Def.Name} 소환 ({m.Def.Stars}★ {m.Def.Element})";
        }

        public string TryBuyScroll()
        {
            return Island.BuyScroll()
                ? $"스크롤 구매 (−{IslandState.ScrollGoldCost})"
                : "골드가 부족합니다";
        }

        public string TryEnhance(string uid)
        {
            return Island.TryEnhance(uid)
                ? $"강화 완료 (−{IslandState.EnhanceGoldCost})"
                : "강화 실패";
        }

        public string TryWish()
        {
            return Island.TryWish() ? "소원 완료" : "오늘은 이미 소원함";
        }
    }
}
