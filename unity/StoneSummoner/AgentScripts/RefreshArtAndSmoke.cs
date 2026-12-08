using UnityEditor;
using UnityEngine;
using StoneSummoner.Data;
using StoneSummoner.Loop;
using StoneSummoner.UI;
using System.Linq;

AssetDatabase.Refresh();
MonsterCatalog.Ensure();
StageCatalog.Ensure();

var portrait = ArtSprites.Portrait("wolf_fighter_fire");
var hub = ArtSprites.Hub("bldg-summon");
var gold = ArtSprites.Res("gold");
var bg = ArtSprites.BattleBg("map-01");

var catalogOk = MonsterCatalog.Entries.Count;
var stagesOk = StageCatalog.All.Count;

if (!Application.isPlaying)
{
    return $"EDIT catalog={catalogOk} stages={stagesOk} portrait={(portrait != null)} hub={(hub != null)} gold={(gold != null)} bg={(bg != null)}";
}

var dir = GameDirector.Instance;
dir.StatusMessage = dir.TrySummon();
dir.BeginBattle(StageCatalog.All[0].id);
var battle = dir.Battle;
return $"PLAY catalog={catalogOk} stages={stagesOk} battle={(battle != null)} bgId={battle?.BattleBgId} artP={(portrait != null)}";
