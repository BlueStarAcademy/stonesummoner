using UnityEditor;
using UnityEngine;
using StoneSummoner.UI;
using StoneSummoner.Home;

AssetDatabase.Refresh();
AssetDatabase.ImportAsset("Assets/Art/Home", ImportAssetOptions.ImportRecursive);
AssetDatabase.ImportAsset("Assets/Scripts/Home/IslandLayout.cs", ImportAssetOptions.ForceUpdate);
AssetDatabase.ImportAsset("Assets/Scripts/UI/IslandMapPan.cs", ImportAssetOptions.ForceUpdate);
AssetDatabase.ImportAsset("Assets/Scripts/UI/GameShellUI.cs", ImportAssetOptions.ForceUpdate);

var tri = ArtSprites.HomeIsland();
var sky = ArtSprites.HomeSky();
var summon = ArtSprites.Hub("bldg-summon");
return $"tri={(tri!=null)} sky={(sky!=null)} summon={(summon!=null)} spots={IslandLayout.Spots.Count}";
