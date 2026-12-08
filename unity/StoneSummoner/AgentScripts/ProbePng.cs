using UnityEditor;
using UnityEngine;
using StoneSummoner.UI;
using StoneSummoner.Data;

AssetDatabase.Refresh();
MonsterCatalog.Ensure();
StageCatalog.Ensure();
var portrait = ArtSprites.Portrait("wolf_fighter_fire");
var hub = ArtSprites.Hub("bldg-summon");
var gold = ArtSprites.Res("gold");
var bg = ArtSprites.BattleBg("map-01");
var still = ArtSprites.BattleFront("wolf_fighter_fire");
return $"catalog={MonsterCatalog.Entries.Count} stages={StageCatalog.All.Count} portrait={(portrait!=null)} hub={(hub!=null)} gold={(gold!=null)} bg={(bg!=null)} still={(still!=null)}";
