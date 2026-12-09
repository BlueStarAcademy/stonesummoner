using StoneSummoner.Data;
using UnityEngine;

namespace StoneSummoner.Home
{
    public sealed class IslandState
    {
        public int Gold { get; private set; } = 2500;
        public int Crystal { get; private set; } = 30;
        public int Energy { get; private set; } = 30;
        public int EnergyMax { get; } = 30;
        public float PondStored { get; private set; } = 800;
        public float PondCap { get; } = 4000f;
        public float ManaPerHour { get; } = 441f;
        public float MineStored { get; private set; } = 0.4f;
        public float MineCap { get; } = 3f;
        public float CrystalPerHour { get; } = 0.1f;
        public RosterState Roster { get; } = new RosterState();
        public string LastSummonName { get; private set; } = "";
        public int ClearedStageIndex { get; private set; } = -1;
        public int LastWishDay { get; private set; } = -1;
        double lastUnix;

        public const int ScrollGoldCost = 100;
        public const int EnhanceGoldCost = 150;

        public IslandState()
        {
            lastUnix = Now();
        }

        static double Now() =>
            (System.DateTime.UtcNow - new System.DateTime(1970, 1, 1)).TotalSeconds;

        public void TickProduction()
        {
            var now = Now();
            var dtHours = (now - lastUnix) / 3600.0;
            lastUnix = now;
            PondStored = Mathf.Min(PondCap, PondStored + (float)(ManaPerHour * dtHours));
            MineStored = Mathf.Min(MineCap, MineStored + (float)(CrystalPerHour * dtHours));
        }

        public int CollectPond()
        {
            TickProduction();
            var gained = Mathf.FloorToInt(PondStored);
            PondStored -= gained;
            Gold += gained;
            return gained;
        }

        public int CollectMine()
        {
            TickProduction();
            var gained = Mathf.FloorToInt(MineStored);
            MineStored -= gained;
            Crystal += gained;
            return gained;
        }

        public bool TryWish()
        {
            var day = System.DateTime.UtcNow.DayOfYear;
            if (LastWishDay == day) return false;
            LastWishDay = day;
            Gold += 200;
            Crystal += 1;
            return true;
        }

        public bool SpendEnergy(int n)
        {
            if (Energy < n) return false;
            Energy -= n;
            return true;
        }

        public bool BuyScroll()
        {
            if (Gold < ScrollGoldCost) return false;
            Gold -= ScrollGoldCost;
            Roster.Scrolls++;
            return true;
        }

        public OwnedMonster Summon()
        {
            var m = Roster.SummonWithScroll();
            LastSummonName = m == null ? "" : m.Def.Name;
            return m;
        }

        public bool TryEnhance(string uid)
        {
            var g = Gold;
            if (!Roster.TryEnhance(uid, EnhanceGoldCost, ref g)) return false;
            Gold = g;
            return true;
        }

        public void MarkStageCleared(int flatIndex)
        {
            if (flatIndex > ClearedStageIndex) ClearedStageIndex = flatIndex;
        }

        public bool IsStageUnlocked(int flatIndex) => flatIndex <= ClearedStageIndex + 1;

        public void GrantBattleReward(bool won, int captures, int stageFlatIndex = -1)
        {
            if (won)
            {
                Gold += 150 + captures * 20;
                Crystal += 1;
                Energy = Mathf.Min(EnergyMax, Energy + 2);
                if (UnityEngine.Random.value < 0.35f) Roster.Scrolls++;
                if (stageFlatIndex >= 0) MarkStageCleared(stageFlatIndex);
            }
            else
            {
                Gold += 40;
            }
        }
    }
}
