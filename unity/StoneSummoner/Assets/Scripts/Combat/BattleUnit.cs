using StoneSummoner.Data;

namespace StoneSummoner.Combat
{
    public sealed class BattleUnit
    {
        public string Id;
        public string MonsterId;
        public string Name;
        public TeamId Team;
        public UnitKind Kind;
        public Element Element;
        public UnitStats Stats;
        public int Hp;
        public float Atb;
        public SkillDef[] Skills = System.Array.Empty<SkillDef>();
        public int[] SkillCd = System.Array.Empty<int>();
        public int Mana;
        public int ManaMax = 100;

        public bool IsAliveMonster => Kind == UnitKind.Monster && Hp > 0;

        public static BattleUnit FromOwned(OwnedMonster owned, TeamId team)
        {
            var def = owned.Def;
            var stats = owned.CombatStats;
            var unit = new BattleUnit
            {
                Id = owned.Uid,
                MonsterId = owned.MonsterId,
                Name = def.Name,
                Team = team,
                Kind = UnitKind.Monster,
                Element = def.Element,
                Stats = stats,
                Hp = stats.Hp,
                Atb = 0f,
                Skills = def.Skills,
                SkillCd = new int[def.Skills.Length]
            };
            return unit;
        }

        public static BattleUnit Monster(string id, string name, TeamId team, Element element, UnitStats stats, SkillDef[] skills = null)
        {
            skills ??= new[]
            {
                new SkillDef("s1", "Strike", 1f, 0),
                new SkillDef("s2", "Skill", 1.35f, 2),
                new SkillDef("s3", "Burst", 1.8f, 3)
            };
            return new BattleUnit
            {
                Id = id,
                Name = name,
                Team = team,
                Kind = UnitKind.Monster,
                Element = element,
                Stats = stats,
                Hp = stats.Hp,
                Skills = skills,
                SkillCd = new int[skills.Length]
            };
        }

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
                Mana = 0,
                ManaMax = 100,
                Skills = new[] { new SkillDef("ult", "Jinmun", 2.2f, 0) },
                SkillCd = new[] { 0 }
            };

        public void TakeDamage(int amount)
        {
            if (Kind == UnitKind.Summoner) return;
            Hp = System.Math.Max(0, Hp - amount);
        }

        public void Heal(int amount)
        {
            if (!IsAliveMonster) return;
            Hp = System.Math.Min(Stats.Hp, Hp + amount);
        }

        public void TickCooldowns()
        {
            for (var i = 0; i < SkillCd.Length; i++)
                if (SkillCd[i] > 0) SkillCd[i]--;
        }

        public bool CanUse(int skillIndex) =>
            skillIndex >= 0 && skillIndex < Skills.Length && SkillCd[skillIndex] <= 0;
    }
}
