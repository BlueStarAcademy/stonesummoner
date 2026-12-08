using UnityEngine;

namespace StoneSummoner.Home
{
    public sealed class IslandState
    {
        public int Gold { get; private set; } = 500;
        public int Crystal { get; private set; } = 0;
        public int Energy { get; private set; } = 30;
        public int EnergyMax { get; } = 30;
        public float PondStored { get; private set; }
        public float PondCap { get; } = 4000f;
        public float ManaPerHour { get; } = 441f;
        double lastUnix;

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
        }

        public int CollectPond()
        {
            TickProduction();
            var gained = Mathf.FloorToInt(PondStored);
            PondStored -= gained;
            Gold += gained;
            return gained;
        }

        public bool SpendEnergy(int n)
        {
            if (Energy < n) return false;
            Energy -= n;
            return true;
        }

        public void GrantBattleReward(bool won, int captures)
        {
            if (won)
            {
                Gold += 150 + captures * 20;
                Crystal += 1;
                Energy = Mathf.Min(EnergyMax, Energy + 2);
            }
            else
            {
                Gold += 40;
            }
        }
    }
}
