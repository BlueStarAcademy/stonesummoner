using UnityEditor;
using UnityEngine;
using System.Linq;

var hub = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Hub/bldg-summon.webp");
var web = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Web/monster/wolf_fighter_fire.webp");
var bg = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Battle/Bg/map-01.webp");
var guids = AssetDatabase.FindAssets("bldg-summon t:Texture2D");
return $"hubAssets={hub.Length} webAssets={web.Length} bgAssets={bg.Length} find={guids.Length} sample={(guids.Length>0?AssetDatabase.GUIDToAssetPath(guids[0]):"")}";
