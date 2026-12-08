using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Mengatur import setting seluruh file backsound di Assets/Resources/Audio/Backsound/
/// agar menggunakan Streaming dan loadInBackground supaya tidak membuat frame hitch saat pindah scene.
/// </summary>
[InitializeOnLoad]
public class BgmAudioImporter : AssetPostprocessor
{
    private const string BacksoundFolder = "Assets/Resources/Audio/Backsound/";

    static BgmAudioImporter()
    {
        EditorApplication.delayCall += ConfigureAllIfNeeded;
    }

    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(BacksoundFolder))
        {
            return;
        }

        AudioImporter importer = (AudioImporter)assetImporter;
        ApplyBgmImportSettings(importer);
    }

    [MenuItem("Tools/Configure Backsound Audio Import")]
    public static void ConfigureAllBacksoundAudio()
    {
        if (!Directory.Exists(BacksoundFolder))
        {
            return;
        }

        string[] files = Directory.GetFiles(BacksoundFolder, "*.mp3", SearchOption.TopDirectoryOnly);
        foreach (string rawPath in files)
        {
            string path = rawPath.Replace("\\", "/");
            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null)
            {
                continue;
            }

            if (ApplyBgmImportSettings(importer))
            {
                importer.SaveAndReimport();
            }
        }
    }

    private static void ConfigureAllIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !Directory.Exists(BacksoundFolder))
        {
            return;
        }

        string[] files = Directory.GetFiles(BacksoundFolder, "*.mp3", SearchOption.TopDirectoryOnly);
        foreach (string rawPath in files)
        {
            string path = rawPath.Replace("\\", "/");
            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null)
            {
                continue;
            }

            if (!importer.loadInBackground || importer.defaultSampleSettings.loadType != AudioClipLoadType.Streaming)
            {
                ConfigureAllBacksoundAudio();
                return;
            }
        }
    }

    private static bool ApplyBgmImportSettings(AudioImporter importer)
    {
        bool changed = false;

        if (!importer.loadInBackground)
        {
            importer.loadInBackground = true;
            changed = true;
        }

        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        if (settings.loadType != AudioClipLoadType.Streaming)
        {
            settings.loadType = AudioClipLoadType.Streaming;
            importer.defaultSampleSettings = settings;
            changed = true;
        }

        return changed;
    }
}
