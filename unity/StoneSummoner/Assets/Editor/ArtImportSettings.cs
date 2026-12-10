using UnityEditor;
using UnityEngine;

namespace StoneSummoner.EditorTools
{
    /// <summary>
    /// Force WebP/PNG under Assets/Resources/Art to import as UI Sprites (preserve aspect / alpha).
    /// </summary>
    public sealed class ArtImportSettings : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            var norm = assetPath.Replace('\\', '/');
            if (!norm.Contains("/Resources/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;

            int maxSize;
            if (norm.Contains("/Home/") || norm.Contains("/home-island"))
                maxSize = 2048;
            else if (norm.Contains("/Monster/"))
                maxSize = 1024;
            else if (norm.Contains("/Battle/Bg/"))
                maxSize = 1024;
            else if (norm.Contains("/Hub/"))
                maxSize = 512;
            else
                maxSize = 512;

            importer.maxTextureSize = maxSize;
            var defSettings = importer.GetDefaultPlatformTextureSettings();
            if (defSettings.maxTextureSize != maxSize)
            {
                defSettings.maxTextureSize = maxSize;
                importer.SetPlatformTextureSettings(defSettings);
            }
        }

        [MenuItem("StoneSummoner/Reimport Art Sprites")]
        static void ReimportArt()
        {
            AssetDatabase.ImportAsset("Assets/Resources/Art", ImportAssetOptions.ImportRecursive);
            Debug.Log("Reimported Assets/Resources/Art");
        }
    }
}
