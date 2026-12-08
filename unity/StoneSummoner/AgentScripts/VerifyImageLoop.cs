using System.Linq;
using StoneSummoner.Loop;
using StoneSummoner.Data;
using StoneSummoner.Board;
using StoneSummoner.UI;
using UnityEngine;

if (!Application.isPlaying)
    return "FAIL: not playing";

MonsterCatalog.Ensure();
StageCatalog.Ensure();
var dir = GameDirector.Instance;
if (dir == null) return "FAIL: no director";

var island = dir.Island;
island.Roster.Scrolls = Mathf.Max(island.Roster.Scrolls, 2);
dir.TrySummon();

var last = island.Roster.Owned.Last();
var portrait = ArtSprites.Portrait(last.Def.ArtKey);
if (portrait == null) return "FAIL: portrait null after summon";

var stage = StageCatalog.All[0];
dir.BeginBattle(stage.id);
var battle = dir.Battle;
if (battle == null) return $"FAIL: battle null ({dir.StatusMessage})";

var bg = ArtSprites.BattleBg(battle.BattleBgId);
var ally = battle.Units.First(u => u.Team == TeamId.Ally && u.Kind == UnitKind.Monster);
var still = ArtSprites.BattleFront(MonsterCatalog.Get(ally.MonsterId).ArtKey);

for (var i = 0; i < 20 && !battle.Finished && !battle.WaitingForSkill; i++)
{
    var moves = battle.Board.LegalMoves(StoneColor.Black);
    if (moves.Count == 0) break;
    battle.TryPlayerPlace(moves[0]);
}
if (battle.WaitingForSkill) battle.TryUseSkill(0);
var sm = battle.AllySummoner;
if (sm != null)
{
    sm.Mana = sm.ManaMax;
    battle.TrySummonerUlt();
}

return $"OK cat={MonsterCatalog.Entries.Count} stages={StageCatalog.All.Count} portrait={(portrait != null)} bg={(bg != null)} still={(still != null)} log={battle.LastLog}";
