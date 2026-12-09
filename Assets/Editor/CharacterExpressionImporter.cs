using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Mengatur import setting seluruh sprite ekspresi karakter di Assets/Resources/Characters/
/// agar otomatis bertipe Sprite dengan transparansi alpha dan filter yang tajam.
/// </summary>
[InitializeOnLoad]
public class CharacterExpressionImporter : AssetPostprocessor
{
    private const string CharacterFolder = "Assets/Resources/Characters/";

    static CharacterExpressionImporter()
    {
        EditorApplication.delayCall += ConfigureAllIfNeeded;
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(CharacterFolder))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        ApplyCharacterImportSettings(importer);
    }

    [MenuItem("Tools/Configure Character Expression Sprites")]
    public static void ConfigureAllCharacterSprites()
    {
        if (!Directory.Exists(CharacterFolder))
        {
            return;
        }

        string[] files = Directory.GetFiles(CharacterFolder, "*.png", SearchOption.AllDirectories);
        foreach (string rawPath in files)
        {
            string path = rawPath.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            if (ApplyCharacterImportSettings(importer))
            {
                importer.SaveAndReimport();
            }
        }
    }

    private static void ConfigureAllIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !Directory.Exists(CharacterFolder))
        {
            return;
        }

        string[] files = Directory.GetFiles(CharacterFolder, "*.png", SearchOption.AllDirectories);
        foreach (string rawPath in files)
        {
            string path = rawPath.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            if (NeedsConfiguration(importer))
            {
                ConfigureAllCharacterSprites();
                return;
            }
        }
    }

    private static bool NeedsConfiguration(TextureImporter importer)
    {
        return importer.textureType != TextureImporterType.Sprite
            || !importer.alphaIsTransparency
            || importer.mipmapEnabled
            || importer.filterMode != FilterMode.Bilinear
            || importer.wrapMode != TextureWrapMode.Clamp;
    }

    private static bool ApplyCharacterImportSettings(TextureImporter importer)
    {
        bool changed = false;

        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            changed = true;
        }

        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            changed = true;
        }

        if (importer.mipmapEnabled)
        {
            importer.mipmapEnabled = false;
            changed = true;
        }

        if (importer.filterMode != FilterMode.Bilinear)
        {
            importer.filterMode = FilterMode.Bilinear;
            changed = true;
        }

        if (importer.wrapMode != TextureWrapMode.Clamp)
        {
            importer.wrapMode = TextureWrapMode.Clamp;
            changed = true;
        }

        return changed;
    }
}
