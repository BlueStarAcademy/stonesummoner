using StoneSummoner.Data;

namespace StoneSummoner.Combat
{
    public sealed class BattleUnit
    {
        public string Id;
        public string Name;
        public TeamId Team;
        public UnitKind Kind;
        public Element Element;
        public UnitStats Stats;
        public int Hp;
        public float Atb;
        public float SkillCoeff = 1f;

        public bool IsAliveMonster => Kind == UnitKind.Monster && Hp > 0;

        public static BattleUnit Monster(string id, string name, TeamId team, Element element, UnitStats stats) =>
            new BattleUnit
            {
                Id = id,
                Name = name,
                Team = team,
                Kind = UnitKind.Monster,
                Element = element,
                Stats = stats,
                Hp = stats.Hp,
                Atb = 0f,
                SkillCoeff = 1f
            };

        public static BattleUnit Summoner(string id, string name, TeamId team, Element element, UnitStats stats) =>
            new BattleUnit
            {
                Id = id,
                Name = name,
                Team = team,
                Kind = UnitKind.Summoner,
                Element = element,
                Stats = stats,
                Hp = stats.Hp,
                Atb = 0f,
                SkillCoeff = 1.2f
            };

        public void TakeDamage(int amount)
        {
            if (Kind == UnitKind.Summoner) return;
            Hp = System.Math.Max(0, Hp - amount);
        }
    }
}
