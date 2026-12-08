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

        public event Action Changed;

        public BattleRuntime(int boardSize = 5)
        {
            Board = new BoardGrid(boardSize);
            SeedDemoRoster();
        }

        void SeedDemoRoster()
        {
            Units.Add(BattleUnit.Summoner("ally_sum", "Summoner", TeamId.Ally, Element.Fire,
                UnitStats.Make(1200, 180, 80, 100)));
            Units.Add(BattleUnit.Monster("ally_m1", "Flame Pup", TeamId.Ally, Element.Fire,
                UnitStats.Make(2200, 240, 110, 98)));
            Units.Add(BattleUnit.Monster("ally_m2", "Leaf Sprite", TeamId.Ally, Element.Wind,
                UnitStats.Make(2000, 210, 100, 105)));
            Units.Add(BattleUnit.Monster("enemy_m1", "Tide Imp", TeamId.Enemy, Element.Water,
                UnitStats.Make(2100, 230, 105, 100)));
            Units.Add(BattleUnit.Monster("enemy_m2", "Shade Bat", TeamId.Enemy, Element.Dark,
                UnitStats.Make(1900, 250, 90, 110)));
        }

        public IEnumerable<BattleUnit> AliveMonsters(TeamId team) =>
            Units.Where(u => u.Team == team && u.IsAliveMonster);

        public bool TryPlayerPlace(Point point)
        {
            if (Finished || NextPlayerColor != StoneColor.Black) return false;
            var outcome = Board.Play(StoneColor.Black, point);
            if (!outcome.Ok)
            {
                LastLog = outcome.Reason;
                Changed?.Invoke();
                return false;
            }

            AllyCaptures += outcome.CapturedCount;
            Amplify = Damage.ClampAmplify(Amplify + 0.04f + outcome.CapturedCount * 0.06f);
            LastLog = outcome.CapturedCount > 0
                ? $"Capture {outcome.CapturedCount} · Amp {Amplify:0.00}"
                : $"Stone ({point.X},{point.Y}) · Amp {Amplify:0.00}";
            TickAtbAfterStone();
            EvaluateFinish();
            if (!Finished)
            {
                NextPlayerColor = StoneColor.White;
                EnemyTurn();
            }
            Changed?.Invoke();
            return true;
        }

        void EnemyTurn()
        {
            if (Finished) return;
            var moves = Board.LegalMoves(StoneColor.White);
            if (moves.Count == 0)
            {
                NextPlayerColor = StoneColor.Black;
                return;
            }

            // Prefer captures / center-ish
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
                LastLog = $"Enemy ({best.X},{best.Y})" +
                          (outcome.CapturedCount > 0 ? $" capture {outcome.CapturedCount}" : "");
                TickAtbAfterStone();
                EvaluateFinish();
            }

            NextPlayerColor = StoneColor.Black;
        }

        void TickAtbAfterStone()
        {
            foreach (var u in Units)
            {
                if (u.Kind != UnitKind.Monster || u.Hp <= 0) continue;
                u.Atb += u.Stats.Spd * 0.35f;
            }

            // Resolve ready units in SPD order
            var ready = Units
                .Where(u => u.Kind == UnitKind.Monster && u.Hp > 0 && u.Atb >= AtbThreshold)
                .OrderByDescending(u => u.Stats.Spd)
                .ToList();

            foreach (var actor in ready)
            {
                if (actor.Hp <= 0) continue;
                actor.Atb -= AtbThreshold;
                ResolveAutoAttack(actor);
                if (Finished) break;
            }
        }

        void ResolveAutoAttack(BattleUnit actor)
        {
            var foes = AliveMonsters(actor.Team == TeamId.Ally ? TeamId.Enemy : TeamId.Ally).ToList();
            if (foes.Count == 0) return;
            var target = foes.OrderBy(f => f.Hp).First();
            var (dmg, crit, _) = Damage.Compute(
                actor.Stats.Atk,
                actor.SkillCoeff,
                actor.Element,
                target.Element,
                target.Stats.Def,
                Amplify,
                actor.Stats.CritRate,
                actor.Stats.CritDmg);
            target.TakeDamage(dmg);
            LastLog = $"{actor.Name} → {target.Name} {dmg}{(crit ? " CRIT" : "")}";
            EvaluateFinish();
        }

        void EvaluateFinish()
        {
            var allyAlive = AliveMonsters(TeamId.Ally).Any();
            var enemyAlive = AliveMonsters(TeamId.Enemy).Any();
            if (!enemyAlive)
            {
                Finished = true;
                AllyWon = true;
                LastLog = "Victory";
            }
            else if (!allyAlive)
            {
                Finished = true;
                AllyWon = false;
                LastLog = "Defeat";
            }
        }
    }
}
