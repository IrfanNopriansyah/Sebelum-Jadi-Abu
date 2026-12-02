using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Mengatur import setting tekstur kursor di Assets/Resources/Cursors secara otomatis
/// agar tajam, tanpa kompresi, dan siap dipakai oleh UnityEngine.Cursor.SetCursor.
/// </summary>
[InitializeOnLoad]
public class CursorTextureImporter : AssetPostprocessor
{
    private const string CursorFolder = "Assets/Resources/Cursors/";
    private const string DefaultCursorPath = "Assets/Resources/Cursors/Cursor_Default.png";
    private static readonly Vector2 DefaultHotspot = new Vector2(10f, 6f);

    static CursorTextureImporter()
    {
        EditorApplication.delayCall += ConfigureAllIfNeeded;
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(CursorFolder))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        ApplyCursorImportSettings(importer);
    }

    [MenuItem("Tools/Configure Game Cursor Textures")]
    public static void ConfigureAllCursorTextures()
    {
        if (!Directory.Exists(CursorFolder))
        {
            return;
        }

        string[] files = Directory.GetFiles(CursorFolder, "*.png", SearchOption.TopDirectoryOnly);
        foreach (string rawPath in files)
        {
            string path = rawPath.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            if (ApplyCursorImportSettings(importer))
            {
                importer.SaveAndReimport();
            }
        }

        ApplyPlayerDefaultCursor();
    }

    private static void ConfigureAllIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        Texture2D defaultTex = AssetDatabase.LoadAssetAtPath<Texture2D>(DefaultCursorPath);
        if (defaultTex == null)
        {
            return;
        }

        TextureImporter importer = AssetImporter.GetAtPath(DefaultCursorPath) as TextureImporter;
        bool needsReimport = importer != null && importer.textureType != TextureImporterType.Cursor;
        bool needsPlayerSetting = PlayerSettings.defaultCursor != defaultTex;

        if (needsReimport)
        {
            ConfigureAllCursorTextures();
        }
        else if (needsPlayerSetting)
        {
            ApplyPlayerDefaultCursor();
        }
    }

    private static bool ApplyCursorImportSettings(TextureImporter importer)
    {
        bool changed = false;

        if (importer.textureType != TextureImporterType.Cursor)
        {
            importer.textureType = TextureImporterType.Cursor;
            changed = true;
        }

        if (!importer.isReadable)
        {
            importer.isReadable = true;
            changed = true;
        }

        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            changed = true;
        }

        if (importer.npotScale != TextureImporterNPOTScale.None)
        {
            importer.npotScale = TextureImporterNPOTScale.None;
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

        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            changed = true;
        }

        if (importer.maxTextureSize != 128)
        {
            importer.maxTextureSize = 128;
            changed = true;
        }

        return changed;
    }

    private static void ApplyPlayerDefaultCursor()
    {
        Texture2D defaultTex = AssetDatabase.LoadAssetAtPath<Texture2D>(DefaultCursorPath);
        if (defaultTex != null)
        {
            PlayerSettings.defaultCursor = defaultTex;
            PlayerSettings.cursorHotspot = DefaultHotspot;
        }
    }
}
