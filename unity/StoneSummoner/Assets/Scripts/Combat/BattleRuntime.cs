using System;
using System.Collections.Generic;
using System.Linq;
using StoneSummoner.Board;
using StoneSummoner.Data;
using UnityEngine;
using BoardGrid = StoneSummoner.Board.Board;

namespace StoneSummoner.Combat
{
    public sealed class BattleRuntime
    {
        const float AtbThreshold = 100f;

        public BoardGrid Board { get; }
        public List<BattleUnit> Units { get; } = new List<BattleUnit>();
        public float Amplify { get; private set; } = 1f;
        public int AllyCaptures { get; private set; }
        public int EnemyCaptures { get; private set; }
        public bool Finished { get; private set; }
        public bool AllyWon { get; private set; }
        public string LastLog { get; private set; } = "";
        public StoneColor NextPlayerColor { get; private set; } = StoneColor.Black;
        public BattleUnit PendingActor { get; private set; }
        public bool WaitingForSkill => PendingActor != null && !Finished;

        public event Action Changed;
        public string BattleBgId { get; }

        public BattleRuntime(
            IReadOnlyList<OwnedMonster> party,
            int boardSize = 5,
            IReadOnlyList<string> enemyIds = null,
            int enemyLevel = 1,
            string battleBgId = "map-01")
        {
            BattleBgId = string.IsNullOrEmpty(battleBgId) ? "map-01" : battleBgId;
            Board = new BoardGrid(Mathf.Clamp(boardSize, 5, 9));
            Units.Add(BattleUnit.Summoner("ally_sum", "Summoner", TeamId.Ally, Element.Fire,
                UnitStats.Make(1200, 200, 80, 100)));

            if (party != null && party.Count > 0)
            {
                foreach (var m in party.Take(4))
                    Units.Add(BattleUnit.FromOwned(m, TeamId.Ally));
            }
            else
            {
                Units.Add(BattleUnit.FromOwned(new OwnedMonster { Uid = "fallback1", MonsterId = "wolf_fighter_fire" }, TeamId.Ally));
                Units.Add(BattleUnit.FromOwned(new OwnedMonster { Uid = "fallback2", MonsterId = "forest_sprite_wind" }, TeamId.Ally));
            }

            var foes = enemyIds != null && enemyIds.Count > 0
                ? enemyIds
                : new[] { "cinder_imp_fire", "gale_bat_wind" };
            var i = 0;
            foreach (var id in foes.Take(4))
            {
                Units.Add(BattleUnit.FromOwned(new OwnedMonster
                {
                    Uid = $"enemy{++i}",
                    MonsterId = id,
                    Level = Mathf.Max(1, enemyLevel)
                }, TeamId.Enemy));
            }
        }

        public BattleUnit AllySummoner => Units.FirstOrDefault(u => u.Kind == UnitKind.Summoner && u.Team == TeamId.Ally);

        public IEnumerable<BattleUnit> AliveMonsters(TeamId team) =>
            Units.Where(u => u.Team == team && u.IsAliveMonster);

        public bool TryPlayerPlace(Point point)
        {
            if (Finished || WaitingForSkill || NextPlayerColor != StoneColor.Black) return false;
            var outcome = Board.Play(StoneColor.Black, point);
            if (!outcome.Ok)
            {
                LastLog = outcome.Reason;
                Changed?.Invoke();
                return false;
            }

            AllyCaptures += outcome.CapturedCount;
            Amplify = Damage.ClampAmplify(Amplify + 0.04f + outcome.CapturedCount * 0.06f);
            GainMana(TeamId.Ally, 8 + outcome.CapturedCount * 6);
            LastLog = outcome.CapturedCount > 0
                ? $"Capture {outcome.CapturedCount} · Amp {Amplify:0.00}"
                : $"Stone ({point.X},{point.Y}) · Amp {Amplify:0.00}";
            TickAtbAfterStone();
            EvaluateFinish();
            if (!Finished && !WaitingForSkill)
            {
                NextPlayerColor = StoneColor.White;
                EnemyTurn();
            }
            Changed?.Invoke();
            return true;
        }

        public bool TryUseSkill(int skillIndex)
        {
            if (!WaitingForSkill || PendingActor == null) return false;
            var actor = PendingActor;
            if (!actor.CanUse(skillIndex))
            {
                LastLog = "Skill on cooldown";
                Changed?.Invoke();
                return false;
            }

            ResolveSkill(actor, skillIndex);
            actor.Atb = Mathf.Max(0, actor.Atb - AtbThreshold);
            PendingActor = null;
            ContinueAtbQueue();
            EvaluateFinish();
            if (!Finished && !WaitingForSkill && NextPlayerColor == StoneColor.White)
                EnemyTurn();
            Changed?.Invoke();
            return true;
        }

        public bool TrySummonerUlt()
        {
            if (Finished || WaitingForSkill) return false;
            var sm = AllySummoner;
            if (sm == null || sm.Mana < sm.ManaMax) return false;
            sm.Mana = 0;
            var foes = AliveMonsters(TeamId.Enemy).ToList();
            if (foes.Count == 0) return false;
            var target = foes.OrderBy(f => f.Hp).First();
            var (dmg, crit, _) = Damage.Compute(sm.Stats.Atk, 2.2f, sm.Element, target.Element, target.Stats.Def, Amplify, sm.Stats.CritRate, sm.Stats.CritDmg);
            target.TakeDamage(dmg);
            LastLog = $"Jinmun → {target.Name} {dmg}{(crit ? " CRIT" : "")}";
            EvaluateFinish();
            Changed?.Invoke();
            return true;
        }

        void EnemyTurn()
        {
            if (Finished || WaitingForSkill) return;
            var moves = Board.LegalMoves(StoneColor.White);
            if (moves.Count == 0)
            {
                NextPlayerColor = StoneColor.Black;
                return;
            }

            Point best = moves[0];
            var bestScore = int.MinValue;
            foreach (var m in moves)
            {
                var trial = Board.Clone();
                var r = trial.Play(StoneColor.White, m);
                var score = r.CapturedCount * 100 - Mathf.Abs(m.X - Board.Size / 2) - Mathf.Abs(m.Y - Board.Size / 2);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = m;
                }
            }

            var outcome = Board.Play(StoneColor.White, best);
            if (outcome.Ok)
            {
                EnemyCaptures += outcome.CapturedCount;
                Amplify = Damage.ClampAmplify(Amplify + 0.02f + outcome.CapturedCount * 0.05f);
                GainMana(TeamId.Enemy, 6 + outcome.CapturedCount * 4);
                LastLog = $"Enemy ({best.X},{best.Y})" + (outcome.CapturedCount > 0 ? $" capture {outcome.CapturedCount}" : "");
                TickAtbAfterStone();
                EvaluateFinish();
            }

            if (!WaitingForSkill) NextPlayerColor = StoneColor.Black;
        }

        void GainMana(TeamId team, int amount)
        {
            foreach (var u in Units)
            {
                if (u.Kind != UnitKind.Summoner || u.Team != team) continue;
                u.Mana = Mathf.Min(u.ManaMax, u.Mana + amount);
            }
        }

        void TickAtbAfterStone()
        {
            foreach (var u in Units)
            {
                if (!u.IsAliveMonster) continue;
                u.Atb += u.Stats.Spd * 0.35f;
                u.TickCooldowns();
            }
            ContinueAtbQueue();
        }

        void ContinueAtbQueue()
        {
            while (!Finished && PendingActor == null)
            {
                var ready = Units
                    .Where(u => u.IsAliveMonster && u.Atb >= AtbThreshold)
                    .OrderByDescending(u => u.Stats.Spd)
                    .FirstOrDefault();
                if (ready == null) break;

                if (ready.Team == TeamId.Ally)
                {
                    PendingActor = ready;
                    LastLog = $"{ready.Name} ready — choose skill";
                    break;
                }

                ready.Atb -= AtbThreshold;
                ResolveAutoAttack(ready);
                EvaluateFinish();
            }
        }

        void ResolveAutoAttack(BattleUnit actor)
        {
            var idx = PickAutoSkill(actor);
            ResolveSkill(actor, idx);
        }

        int PickAutoSkill(BattleUnit actor)
        {
            for (var i = actor.Skills.Length - 1; i >= 0; i--)
                if (actor.CanUse(i)) return i;
            return 0;
        }

        void ResolveSkill(BattleUnit actor, int skillIndex)
        {
            if (actor.Skills.Length == 0)
            {
                skillIndex = 0;
                actor.Skills = new[] { new SkillDef("s1", "Strike", 1f, 0) };
                actor.SkillCd = new[] { 0 };
            }
            skillIndex = Mathf.Clamp(skillIndex, 0, actor.Skills.Length - 1);
            var skill = actor.Skills[skillIndex];
            actor.SkillCd[skillIndex] = skill.Cooldown;

            if (skill.Heal)
            {
                var allies = AliveMonsters(actor.Team).OrderBy(a => a.Hp / (float)a.Stats.Hp).ToList();
                if (allies.Count == 0) return;
                var target = allies[0];
                var heal = Mathf.Max(1, Mathf.RoundToInt(actor.Stats.Atk * skill.Coeff * 0.8f));
                target.Heal(heal);
                LastLog = $"{actor.Name} {skill.Name} → {target.Name} +{heal}";
                return;
            }

            var foes = AliveMonsters(actor.Team == TeamId.Ally ? TeamId.Enemy : TeamId.Ally).ToList();
            if (foes.Count == 0) return;
            var foe = foes.OrderBy(f => f.Hp).First();
            var (dmg, crit, _) = Damage.Compute(
                actor.Stats.Atk, skill.Coeff, actor.Element, foe.Element, foe.Stats.Def,
                Amplify, actor.Stats.CritRate, actor.Stats.CritDmg);
            foe.TakeDamage(dmg);
            LastLog = $"{actor.Name} {skill.Name} → {foe.Name} {dmg}{(crit ? " CRIT" : "")}";
        }

        void EvaluateFinish()
        {
            var allyAlive = AliveMonsters(TeamId.Ally).Any();
            var enemyAlive = AliveMonsters(TeamId.Enemy).Any();
            if (!enemyAlive)
            {
                Finished = true;
                AllyWon = true;
                PendingActor = null;
                LastLog = "Victory";
            }
            else if (!allyAlive)
            {
                Finished = true;
                AllyWon = false;
                PendingActor = null;
                LastLog = "Defeat";
            }
        }
    }
}
