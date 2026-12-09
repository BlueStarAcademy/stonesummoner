using UnityEditor;
using UnityEngine;
using StoneSummoner.UI;

foreach (var p in new[] {
  "Assets/Resources/Art/Home/home-island-tri.png",
  "Assets/Resources/Art/Home/home-island-bg.png"
}) {
  var imp = AssetImporter.GetAtPath(p) as TextureImporter;
  if (imp == null) continue;
  imp.maxTextureSize = 4096;
  imp.textureType = TextureImporterType.Sprite;
  imp.spriteImportMode = SpriteImportMode.Single;
  imp.mipmapEnabled = false;
  imp.SaveAndReimport();
}
ArtSprites.Load("Art/Home/home-island-tri"); // clear? cache in static - need new load
// force uncached by using AssetDatabase
var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Home/home-island-tri.png");
return $"triSprite={(sp!=null)} {sp?.rect.width}x{sp?.rect.height}";
