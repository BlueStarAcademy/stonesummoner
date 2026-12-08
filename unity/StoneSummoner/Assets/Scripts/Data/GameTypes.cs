namespace StoneSummoner.Data
{
    public enum Element
    {
        Fire,
        Water,
        Wind,
        Light,
        Dark
    }

    public enum TeamId
    {
        Ally,
        Enemy
    }

    public enum UnitKind
    {
        Summoner,
        Monster
    }

    [System.Serializable]
    public struct UnitStats
    {
        public int Hp;
        public int Atk;
        public int Def;
        public int Spd;
        public float CritRate;
        public float CritDmg;

        public static UnitStats Make(int hp, int atk, int def, int spd, float critRate = 15f, float critDmg = 50f) =>
            new UnitStats
            {
                Hp = hp,
                Atk = atk,
                Def = def,
                Spd = spd,
                CritRate = critRate,
                CritDmg = critDmg
            };
    }
}
