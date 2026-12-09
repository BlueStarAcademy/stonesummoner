using UnityEditor;
using UnityEngine;
using StoneSummoner.UI;

AssetDatabase.Refresh();
var tri = ArtSprites.HomeIsland();
var sky = ArtSprites.HomeSky();
var hub = ArtSprites.Hub("bldg-summon");
var gold = ArtSprites.Res("gold");
return $"tri={(tri!=null)} {tri?.rect.width}x{tri?.rect.height} sky={(sky!=null)} hub={(hub!=null)} gold={(gold!=null)}";
