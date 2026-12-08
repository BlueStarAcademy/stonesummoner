using StoneSummoner.Combat;
using StoneSummoner.Core;
using StoneSummoner.Home;
using UnityEngine;

namespace StoneSummoner.Loop
{
    public sealed class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }

        public IslandState Island { get; private set; }
        public BattleRuntime Battle { get; private set; }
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
            Island = new IslandState();
        }

        public void BeginBattle()
        {
            Island.TickProduction();
            var party = Island.Roster.PartyMonsters();
            if (party.Count == 0)
            {
                StatusMessage = "Party empty — add monsters";
                return;
            }

            if (!Island.SpendEnergy(5))
            {
                StatusMessage = "Not enough energy";
                return;
            }

            StatusMessage = "";
            Battle = new BattleRuntime(party, 5);
            LastBattleCaptures = 0;
            Battle.Changed += OnBattleChanged;
            GameLoop.Instance.StartBattle();
        }

        void OnBattleChanged()
        {
            if (Battle == null || !Battle.Finished) return;
            LastBattleCaptures = Battle.AllyCaptures;
            Island.GrantBattleReward(Battle.AllyWon, Battle.AllyCaptures);
            if (Battle.AllyWon) GameLoop.Instance.Win();
            else GameLoop.Instance.Lose();
        }

        public void ReturnHome()
        {
            if (Battle != null) Battle.Changed -= OnBattleChanged;
            Battle = null;
            GameLoop.Instance.GoHome();
        }

        public void RestartBattleFromResult()
        {
            ReturnHome();
            BeginBattle();
        }

        public string TrySummon()
        {
            var m = Island.Summon();
            if (m == null) return "Need a scroll";
            return $"Summoned {m.Def.Name} ({m.Def.Stars}★ {m.Def.Element})";
        }

        public string TryBuyScroll()
        {
            return Island.BuyScroll() ? $"Bought scroll (−{IslandState.ScrollGoldCost} gold)" : "Not enough gold";
        }
    }
}
