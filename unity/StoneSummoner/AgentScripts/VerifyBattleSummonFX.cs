using UnityEngine;
using StoneSummoner.Core;
using StoneSummoner.Loop;
using StoneSummoner.UI;
using StoneSummoner.Board;
using StoneSummoner.Data;

if (!Application.isPlaying) return "FAIL not playing";
var dir = GameDirector.Instance;
var fx = Object.FindFirstObjectByType<SummonRevealFX>();
var bfx = Object.FindFirstObjectByType<BattleFX>();
if (dir == null || fx == null || bfx == null)
    return $"FAIL missing dir={(dir!=null)} fx={(fx!=null)} bfx={(bfx!=null)}";

GameLoop.Instance.GoHome();
dir.Island.Roster.Scrolls = Mathf.Max(2, dir.Island.Roster.Scrolls);
var msg = dir.TrySummon();
var last = dir.Island.Roster.Owned[dir.Island.Roster.Owned.Count - 1];
fx.Play(last);
fx.Close();

dir.BeginBattle(StageCatalog.All[0].id);
var b = dir.Battle;
for (var i = 0; i < 12 && !b.Finished && !b.WaitingForSkill; i++)
{
    var moves = b.Board.LegalMoves(StoneColor.Black);
    if (moves.Count == 0) break;
    b.TryPlayerPlace(moves[0]);
}
if (b.WaitingForSkill) b.TryUseSkill(0);
var sm = b.AllySummoner;
if (sm != null) { sm.Mana = sm.ManaMax; b.TrySummonerUlt(); }

return $"OK summon={msg} battle={(b!=null)} log={b.LastLog}";
