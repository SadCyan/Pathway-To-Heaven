using UnityEditor;
using UnityEngine;

// Imports characters as crisp pixel art, and item icons as sprites, so no Inspector setup is needed.
public class CharacterSpriteImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        bool character = assetPath.Contains("Resources/Characters/");
        // Item icons and art get the same treatment, but smoothed.
        bool icon = assetPath.Contains("Resources/Icons/") || assetPath.Contains("Resources/Items/");
        if (!character && !icon) return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = character ? FilterMode.Point : FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
    }
}
