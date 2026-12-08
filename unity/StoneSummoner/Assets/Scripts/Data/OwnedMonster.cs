using System.Collections.Generic;

namespace StoneSummoner.Data
{
    public sealed class OwnedMonster
    {
        public string Uid;
        public string MonsterId;
        public int Level = 1;
        public int[] SkillLevels = { 1, 1, 1 };

        public MonsterDef Def => MonsterCatalog.Get(MonsterId);

        public UnitStats CombatStats
        {
            get
            {
                var b = Def.BaseStats;
                var mul = 1f + (Level - 1) * 0.04f;
                return UnitStats.Make(
                    (int)(b.Hp * mul),
                    (int)(b.Atk * mul),
                    (int)(b.Def * mul),
                    b.Spd,
                    b.CritRate,
                    b.CritDmg);
            }
        }
    }

    public sealed class RosterState
    {
        public readonly List<OwnedMonster> Owned = new List<OwnedMonster>();
        public readonly List<string> PartyUids = new List<string>();
        public int Scrolls = 5;
        int uidSeq;

        public RosterState()
        {
            MonsterCatalog.Ensure();
            Grant("wolf_fighter_fire", true);
            Grant("forest_sprite_wind", true);
            Grant("cinder_imp_fire", true);
        }

        public OwnedMonster Grant(string monsterId, bool addToParty = false)
        {
            var m = new OwnedMonster
            {
                Uid = $"m{++uidSeq}",
                MonsterId = monsterId,
                Level = 1
            };
            Owned.Add(m);
            if (addToParty && PartyUids.Count < 4)
                PartyUids.Add(m.Uid);
            return m;
        }

        public OwnedMonster Find(string uid)
        {
            foreach (var o in Owned)
                if (o.Uid == uid) return o;
            return null;
        }

        public bool ToggleParty(string uid)
        {
            if (PartyUids.Contains(uid))
            {
                PartyUids.Remove(uid);
                return true;
            }
            if (PartyUids.Count >= 4) return false;
            PartyUids.Add(uid);
            return true;
        }

        public List<OwnedMonster> PartyMonsters()
        {
            var list = new List<OwnedMonster>();
            foreach (var uid in PartyUids)
            {
                var m = Find(uid);
                if (m != null) list.Add(m);
            }
            return list;
        }

        public OwnedMonster SummonWithScroll()
        {
            if (Scrolls <= 0) return null;
            Scrolls--;
            var def = MonsterCatalog.RollSummon();
            return Grant(def.Id, PartyUids.Count < 4);
        }

        public bool TryEnhance(string uid, int goldCost, ref int gold)
        {
            var m = Find(uid);
            if (m == null || gold < goldCost) return false;
            gold -= goldCost;
            m.Level++;
            return true;
        }
    }
}
