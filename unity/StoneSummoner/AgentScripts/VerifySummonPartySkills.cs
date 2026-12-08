using System.Linq;
using StoneSummoner.Loop;
using StoneSummoner.Combat;
using StoneSummoner.Data;
using StoneSummoner.Board;
using UnityEngine;

if (!Application.isPlaying)
    return "FAIL: not in play mode";

var dir = GameDirector.Instance;
if (dir == null)
    return "FAIL: GameDirector missing";

var island = dir.Island;
var beforeOwned = island.Roster.Owned.Count;
island.Roster.Scrolls = Mathf.Max(island.Roster.Scrolls, 3);

var summonMsg = dir.TrySummon();
if (island.Roster.Owned.Count <= beforeOwned)
    return $"FAIL: summon did not add monster ({summonMsg})";

var m = island.Roster.Owned.Last();
if (!island.Roster.PartyUids.Contains(m.Uid))
    island.Roster.ToggleParty(m.Uid);
if (island.Roster.PartyMonsters().Count == 0)
    return "FAIL: party empty after toggle";

dir.BeginBattle();
var battle = dir.Battle;
if (battle == null)
    return $"FAIL: battle null ({dir.StatusMessage})";

var placed = 0;
for (var attempt = 0; attempt < 40 && !battle.Finished && !battle.WaitingForSkill; attempt++)
{
    var moves = battle.Board.LegalMoves(StoneColor.Black);
    if (moves.Count == 0) break;
    if (battle.TryPlayerPlace(moves[0])) placed++;
}
if (!battle.WaitingForSkill && !battle.Finished)
    return $"FAIL: skill window never opened after {placed} stones";

var skillOk = false;
if (battle.WaitingForSkill)
    skillOk = battle.TryUseSkill(0);

var sm = battle.AllySummoner;
if (sm == null)
    return "FAIL: ally summoner missing";

// Clear any pending by skipping if needed — wait until not waiting, then ult
for (var i = 0; i < 8 && battle.WaitingForSkill && !battle.Finished; i++)
    battle.TryUseSkill(0);

sm.Mana = sm.ManaMax;
var ultOk = battle.TrySummonerUlt();
if (!ultOk)
    return $"FAIL: Jinmun ult failed waiting={battle.WaitingForSkill} mana={sm.Mana}/{sm.ManaMax} log={battle.LastLog}";

return $"OK owned={island.Roster.Owned.Count} party={island.Roster.PartyUids.Count} placed={placed} skill={skillOk} ult={ultOk} log={battle.LastLog}";
