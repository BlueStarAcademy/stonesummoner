using System;
using System.Collections.Generic;
using UnityEngine;

namespace StoneSummoner.Data
{
    [Serializable]
    public sealed class SkillDto
    {
        public string id;
        public string name;
        public float coeff;
        public int cooldown;
        public bool heal;
    }

    [Serializable]
    public sealed class StatsDto
    {
        public int hp;
        public int atk;
        public int def;
        public int spd;
        public float critRate;
        public float critDmg;
    }

    [Serializable]
    public sealed class MonsterDto
    {
        public string id;
        public string name;
        public string familyId;
        public string artKey;
        public string element;
        public int stars;
        public string role;
        public StatsDto baseStats;
        public SkillDto[] skills;
    }

    [Serializable]
    sealed class MonsterFile
    {
        public MonsterDto[] monsters;
    }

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

        public static SkillDef FromDto(SkillDto d)
        {
            if (d == null) return new SkillDef("s1", "Strike", 1f, 0);
            return new SkillDef(d.id, d.name, d.coeff <= 0 ? 1f : d.coeff, d.cooldown, d.heal);
        }
    }

    public sealed class MonsterDef
    {
        public string Id;
        public string Name;
        public string FamilyId;
        public string ArtKey;
        public Element Element;
        public int Stars;
        public string Role;
        public UnitStats BaseStats;
        public SkillDef[] Skills;

        public static MonsterDef FromDto(MonsterDto d)
        {
            var skills = new List<SkillDef>();
            if (d.skills != null)
                foreach (var s in d.skills) skills.Add(SkillDef.FromDto(s));
            while (skills.Count < 3)
                skills.Add(new SkillDef($"s{skills.Count + 1}", $"S{skills.Count + 1}", 1f + skills.Count * 0.3f, skills.Count));

            var st = d.baseStats ?? new StatsDto { hp = 3000, atk = 200, def = 150, spd = 100, critRate = 20, critDmg = 55 };
            return new MonsterDef
            {
                Id = d.id,
                Name = d.name,
                FamilyId = string.IsNullOrEmpty(d.familyId) ? d.id : d.familyId,
                ArtKey = string.IsNullOrEmpty(d.artKey) ? d.id : d.artKey,
                Element = ArtPaths.ParseElement(d.element),
                Stars = d.stars,
                Role = d.role ?? "",
                BaseStats = UnitStats.Make(st.hp, st.atk, st.def, st.spd, st.critRate, st.critDmg),
                Skills = skills.ToArray()
            };
        }
    }

    public static class MonsterCatalog
    {
        static readonly List<MonsterDef> All = new List<MonsterDef>();
        static readonly Dictionary<string, MonsterDef> ById = new Dictionary<string, MonsterDef>();
        static bool loaded;

        public static IReadOnlyList<MonsterDef> Entries
        {
            get
            {
                Ensure();
                return All;
            }
        }

        public static void Ensure()
        {
            if (loaded) return;
            loaded = true;
            var ta = Resources.Load<TextAsset>("Data/monsters");
            if (ta == null)
            {
                Debug.LogWarning("MonsterCatalog: Resources/Data/monsters.json missing — stub entries");
                SeedStub();
                return;
            }

            var parsed = JsonList.FromWrappedArray<MonsterDto>(ta.text, "monsters");
            foreach (var d in parsed)
                Register(MonsterDef.FromDto(d));

            if (All.Count == 0) SeedStub();
            Debug.Log($"MonsterCatalog loaded {All.Count} monsters");
        }

        static void Register(MonsterDef m)
        {
            if (m == null || string.IsNullOrEmpty(m.Id)) return;
            if (ById.ContainsKey(m.Id)) return;
            ById[m.Id] = m;
            All.Add(m);
        }

        static void SeedStub()
        {
            Register(new MonsterDef
            {
                Id = "wolf_fighter_fire",
                Name = "늑대전사",
                FamilyId = "wolf_fighter",
                ArtKey = "wolf_fighter_fire",
                Element = Element.Fire,
                Stars = 3,
                Role = "attacker",
                BaseStats = UnitStats.Make(3650, 247, 175, 102, 28, 65),
                Skills = new[]
                {
                    new SkillDef("s1", "타격", 1f, 0),
                    new SkillDef("s2", "스킬", 1.35f, 2),
                    new SkillDef("s3", "각성기", 1.8f, 3)
                }
            });
            Register(MonsterDef.FromDto(new MonsterDto
            {
                id = "forest_sprite_wind",
                name = "숲요정",
                familyId = "forest_sprite",
                artKey = "forest_sprite_wind",
                element = "wind",
                stars = 1,
                role = "support",
                baseStats = new StatsDto { hp = 3100, atk = 72, def = 150, spd = 95, critRate = 15, critDmg = 55 },
                skills = new[]
                {
                    new SkillDto { id = "s1", name = "탄", coeff = 0.9f, cooldown = 0 },
                    new SkillDto { id = "s2", name = "치유", coeff = 0.85f, cooldown = 2, heal = true },
                    new SkillDto { id = "s3", name = "가호", coeff = 1.1f, cooldown = 3 }
                }
            }));
        }

        public static MonsterDef Get(string id)
        {
            Ensure();
            if (!string.IsNullOrEmpty(id) && ById.TryGetValue(id, out var m)) return m;
            return All.Count > 0 ? All[0] : null;
        }

        /// <summary>Families with PNG art installed under Assets/Art/Monster (see scripts/unity-sync-art.mjs).</summary>
        static readonly string[] ArtBackedFamilies =
        {
            "wolf_fighter", "forest_sprite", "cinder_imp", "dew_slime", "gale_bat",
            "magic_archer", "capture_hound", "seal_apprentice", "scout_sniper", "dew_healer",
            "steel_armor", "lotus_dancer", "flame_warrior", "seal_elder", "storm_spearmaster",
            "abyss_priest", "glacier_mage", "dragon_knight", "stone_golem", "shadow_thief",
            "mace_soldier", "heal_priest"
        };

        public static MonsterDef RollSummon(System.Random rng = null)
        {
            Ensure();
            rng ??= new System.Random();
            if (All.Count == 0) return null;
            var artPool = All.FindAll(m => System.Array.IndexOf(ArtBackedFamilies, m.FamilyId) >= 0);
            if (artPool.Count == 0) artPool = All;
            if (rng.NextDouble() < 0.12)
            {
                var rare = artPool.FindAll(m => m.Stars >= 4);
                if (rare.Count > 0) return rare[rng.Next(rare.Count)];
            }
            var pool = artPool.FindAll(m => m.Stars <= 3);
            if (pool.Count == 0) pool = artPool;
            return pool[rng.Next(pool.Count)];
        }
    }
}
