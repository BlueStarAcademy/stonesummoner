using UnityEditor;
using UnityEngine;

void Fix(string p, int max) {
  var imp = (TextureImporter)AssetImporter.GetAtPath(p);
  var settings = imp.GetDefaultPlatformTextureSettings();
  settings.maxTextureSize = max;
  settings.overridden = false; // use default max from settings itself
  // In Unity, default platform settings.maxTextureSize IS the default
  imp.SetPlatformTextureSettings(settings);
  // Also clear overridden defaults by rewriting
  settings.overridden = true;
  settings.maxTextureSize = max;
  settings.format = TextureImporterFormat.Automatic;
  settings.textureCompression = TextureImporterCompression.CompressedHQ;
  imp.SetPlatformTextureSettings(settings);

  var android = imp.GetPlatformTextureSettings("Android");
  android.overridden = true;
  android.maxTextureSize = max;
  android.format = TextureImporterFormat.ASTC_6x6;
  imp.SetPlatformTextureSettings(android);

  var standalone = imp.GetPlatformTextureSettings("Standalone");
  standalone.overridden = true;
  standalone.maxTextureSize = max;
  imp.SetPlatformTextureSettings(standalone);

  imp.maxTextureSize = max;
  imp.SaveAndReimport();
}
Fix("Assets/Resources/Art/Home/home-island-tri.png", 4096);
Fix("Assets/Resources/Art/Home/home-island-bg.png", 4096);
var imp2 = (TextureImporter)AssetImporter.GetAtPath("Assets/Resources/Art/Home/home-island-tri.png");
var def = imp2.GetDefaultPlatformTextureSettings();
var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Home/home-island-tri.png");
return $"defMax={def.maxTextureSize} sprite={sp?.rect.width}x{sp?.rect.height}";
