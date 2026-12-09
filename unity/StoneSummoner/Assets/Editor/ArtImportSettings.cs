using UnityEditor;
using UnityEngine;

namespace StoneSummoner.EditorTools
{
    /// <summary>
    /// Force WebP/PNG under Assets/Art to import as UI Sprites (preserve aspect / alpha).
    /// </summary>
    public sealed class ArtImportSettings : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            if (assetPath.Contains("/Home/") || assetPath.Contains("/home-island"))
                importer.maxTextureSize = 4096;
            else if (assetPath.Contains("/monster/") || assetPath.Contains("/Monster/"))
                importer.maxTextureSize = 1024;
            else if (assetPath.Contains("/Battle/Bg") || assetPath.Contains("/Battle\\Bg") || assetPath.Contains("/battle/bg"))
                importer.maxTextureSize = 2048;
            else if (assetPath.Contains("/Hub/"))
                importer.maxTextureSize = 1024;
            else
                importer.maxTextureSize = 512;
        }

        [MenuItem("StoneSummoner/Reimport Art Sprites")]
        static void ReimportArt()
        {
            AssetDatabase.ImportAsset("Assets/Art", ImportAssetOptions.ImportRecursive);
            Debug.Log("Reimported Assets/Art");
        }
    }
}
