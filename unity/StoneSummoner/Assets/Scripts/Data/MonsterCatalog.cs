using System.Collections.Generic;

namespace StoneSummoner.Data
{
    public sealed class SkillDef
    {
        public string Id;
        public string Name;
        public float Coeff;
        public int Cooldown;
        public bool Heal;

        public SkillDef(string id, string name, float coeff, int cooldown, bool heal = false)
        {
            Id = id;
            Name = name;
            Coeff = coeff;
            Cooldown = cooldown;
            Heal = heal;
        }
    }

    public sealed class MonsterDef
    {
        public string Id;
        public string Name;
        public Element Element;
        public int Stars;
        public UnitStats BaseStats;
        public SkillDef[] Skills;

        public MonsterDef(string id, string name, Element element, int stars, UnitStats stats, SkillDef[] skills)
        {
            Id = id;
            Name = name;
            Element = element;
            Stars = stars;
            BaseStats = stats;
            Skills = skills;
        }
    }

    public static class MonsterCatalog
    {
        static readonly List<MonsterDef> All = new List<MonsterDef>
        {
            new MonsterDef("flame_pup_fire", "Flame Pup", Element.Fire, 3,
                UnitStats.Make(2200, 240, 110, 98),
                new[]
                {
                    new SkillDef("s1", "Bite", 1.0f, 0),
                    new SkillDef("s2", "Ember", 1.35f, 2),
                    new SkillDef("s3", "Blaze", 1.8f, 3)
                }),
            new MonsterDef("leaf_sprite_wind", "Leaf Sprite", Element.Wind, 3,
                UnitStats.Make(2000, 210, 100, 105),
                new[]
                {
                    new SkillDef("s1", "Cut", 0.95f, 0),
                    new SkillDef("s2", "Gust", 1.3f, 2),
                    new SkillDef("s3", "Bloom", 0.8f, 3, true)
                }),
            new MonsterDef("tide_imp_water", "Tide Imp", Element.Water, 3,
                UnitStats.Make(2100, 230, 105, 100),
                new[]
                {
                    new SkillDef("s1", "Splash", 1.0f, 0),
                    new SkillDef("s2", "Wave", 1.4f, 2),
                    new SkillDef("s3", "Torrent", 1.75f, 3)
                }),
            new MonsterDef("shade_bat_dark", "Shade Bat", Element.Dark, 3,
                UnitStats.Make(1900, 250, 90, 110),
                new[]
                {
                    new SkillDef("s1", "Scratch", 1.05f, 0),
                    new SkillDef("s2", "Bleed", 1.45f, 2),
                    new SkillDef("s3", "Nightfall", 1.9f, 4)
                }),
            new MonsterDef("holy_lamb_light", "Holy Lamb", Element.Light, 3,
                UnitStats.Make(2300, 190, 120, 96),
                new[]
                {
                    new SkillDef("s1", "Nudge", 0.9f, 0),
                    new SkillDef("s2", "Pray", 0.7f, 2, true),
                    new SkillDef("s3", "Radiance", 1.6f, 3)
                }),
            new MonsterDef("cinder_fox_fire", "Cinder Fox", Element.Fire, 4,
                UnitStats.Make(2400, 280, 115, 108),
                new[]
                {
                    new SkillDef("s1", "Snap", 1.1f, 0),
                    new SkillDef("s2", "Foxfire", 1.5f, 2),
                    new SkillDef("s3", "Wildfire", 2.0f, 4)
                }),
        };

        public static IReadOnlyList<MonsterDef> Entries => All;

        public static MonsterDef Get(string id)
        {
            foreach (var m in All)
                if (m.Id == id) return m;
            return All[0];
        }

        public static MonsterDef RollSummon(System.Random rng = null)
        {
            rng ??= new System.Random();
            // Soft pity: 20% 4★ pool first entry among 4★
            if (rng.NextDouble() < 0.2)
            {
                foreach (var m in All)
                    if (m.Stars >= 4) return m;
            }
            return All[rng.Next(All.Count)];
        }
    }
}
