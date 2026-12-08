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
            if (!Island.SpendEnergy(5))
            {
                Debug.Log("Not enough energy");
                return;
            }

            Battle = new BattleRuntime(5);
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
    }
}
