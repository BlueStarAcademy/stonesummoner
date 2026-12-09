using UnityEditor;
using UnityEngine;

void Fix(string p, int max) {
  var imp = AssetImporter.GetAtPath(p) as TextureImporter;
  if (imp == null) { Debug.Log("missing "+p); return; }
  imp.textureType = TextureImporterType.Sprite;
  imp.spriteImportMode = SpriteImportMode.Single;
  imp.mipmapEnabled = false;
  imp.npotScale = TextureImporterNPOTScale.None;
  imp.alphaIsTransparency = true;
  imp.maxTextureSize = max;
  var def = new TextureImporterPlatformSettings {
    name = "DefaultTexturePlatform",
    overridden = true,
    maxTextureSize = max,
    format = TextureImporterFormat.Automatic,
    textureCompression = TextureImporterCompression.Compressed
  };
  imp.SetPlatformTextureSettings(def);
  var and = new TextureImporterPlatformSettings {
    name = "Android",
    overridden = true,
    maxTextureSize = max,
    format = TextureImporterFormat.ASTC_6x6,
    textureCompression = TextureImporterCompression.Compressed
  };
  imp.SetPlatformTextureSettings(and);
  EditorUtility.SetDirty(imp);
  imp.SaveAndReimport();
}

Fix("Assets/Resources/Art/Home/home-island-tri.png", 4096);
Fix("Assets/Resources/Art/Home/home-island-bg.png", 4096);
var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Home/home-island-tri.png");
return $"ok {sp?.rect.width}x{sp?.rect.height}";
