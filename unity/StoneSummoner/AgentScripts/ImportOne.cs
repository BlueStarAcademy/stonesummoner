using UnityEditor;
using UnityEngine;

var path = "Assets/Art/Hub/bldg-summon.webp";
var importer = AssetImporter.GetAtPath(path);
var type = importer == null ? "null" : importer.GetType().Name;
AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
importer = AssetImporter.GetAtPath(path);
var after = importer == null ? "null" : importer.GetType().Name;
var loaded = AssetDatabase.LoadMainAssetAtPath(path);
return $"importer={type} after={after} loaded={(loaded==null?"null":loaded.GetType().Name)}";
