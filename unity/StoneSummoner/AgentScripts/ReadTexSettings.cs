using UnityEditor;
using UnityEngine;

var p = "Assets/Resources/Art/Home/home-island-tri.png";
var imp = (TextureImporter)AssetImporter.GetAtPath(p);
var settings = imp.GetDefaultPlatformTextureSettings();
var android = imp.GetPlatformTextureSettings("Android");
return $"max={imp.maxTextureSize} defMax={settings.maxTextureSize} defOver={settings.overridden} andMax={android.maxTextureSize} andOver={android.overridden}";
