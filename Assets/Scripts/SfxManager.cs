using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mengelola efek suara (SFX) lintas-scene beserta pengaturan volumenya.
/// Volume disimpan di PlayerPrefs sehingga tetap tersimpan saat game ditutup.
///
/// Cara pakai dari script lain:
///   SfxManager.Play(clip);                 // putar AudioClip (volume otomatis mengikuti Options)
///   SfxManager.Play("SFX_Click");          // putar dari Resources/Audio/SFX/SFX_Click
///   SfxManager.PlayClick();                // putar Resources/Audio/SFX/SFX_Click (jika ada)
///
/// Jika kalian pakai AudioSource sendiri untuk SFX, kalikan volumenya dengan SfxManager.Volume.
/// </summary>
public class SfxManager : MonoBehaviour
{
    private const string ResourceFolder = "Audio/SFX/";
    private const string ClickClipName = "SFX_Click";
    private const string VolumePrefKey = "SFX_Volume";
    private const float DefaultVolume = 0.8f;

    private static SfxManager _instance;

    private AudioSource _source;
    private AudioClip _fallbackBlip;
    private float _volume = DefaultVolume;
    private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();

    /// <summary>Dipanggil setiap volume SFX berubah (nilai 0..1).</summary>
    public static event Action<float> VolumeChanged;

    public static float Volume => EnsureInstance()._volume;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInstance();
    }

    private static SfxManager EnsureInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }

        GameObject go = new GameObject("SfxManager");
        _instance = go.AddComponent<SfxManager>();
        DontDestroyOnLoad(go);
        return _instance;
    }

    /// <summary>Mengatur volume SFX (0..1) dan menyimpannya.</summary>
    public static void SetVolume(float volume)
    {
        SfxManager mgr = EnsureInstance();
        mgr._volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumePrefKey, mgr._volume);
        PlayerPrefs.Save();
        VolumeChanged?.Invoke(mgr._volume);
    }

    /// <summary>Memutar AudioClip sebagai SFX. Volume akhir = volumeScale x volume Options.</summary>
    public static void Play(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null)
        {
            return;
        }

        SfxManager mgr = EnsureInstance();
        if (mgr._volume <= 0f)
        {
            return;
        }

        mgr._source.PlayOneShot(clip, Mathf.Clamp01(volumeScale) * mgr._volume);
    }

    /// <summary>Memutar SFX dari Resources/Audio/SFX/{clipName}.</summary>
    public static void Play(string clipName, float volumeScale = 1f)
    {
        Play(EnsureInstance().LoadClip(clipName), volumeScale);
    }

    /// <summary>Memutar suara klik (Resources/Audio/SFX/SFX_Click). Tidak melakukan apa-apa jika file tidak ada.</summary>
    public static void PlayClick()
    {
        Play(ClickClipName);
    }

    /// <summary>
    /// Memutar suara contoh agar pemain bisa mendengar level volume SFX saat menggeser slider.
    /// Memakai SFX_Click jika ada, jika tidak memakai bunyi "bip" sederhana yang dibuat otomatis.
    /// </summary>
    public static void PlayPreview()
    {
        SfxManager mgr = EnsureInstance();
        AudioClip clip = mgr.LoadClip(ClickClipName);
        if (clip == null)
        {
            clip = mgr.GetFallbackBlip();
        }

        Play(clip);
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePrefKey, DefaultVolume));

        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = false;
        _source.spatialBlend = 0f;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private AudioClip LoadClip(string clipName)
    {
        if (string.IsNullOrEmpty(clipName))
        {
            return null;
        }

        if (_clipCache.TryGetValue(clipName, out AudioClip cached) && cached != null)
        {
            return cached;
        }

        AudioClip loaded = Resources.Load<AudioClip>(ResourceFolder + clipName);
        if (loaded != null)
        {
            _clipCache[clipName] = loaded;
        }

        return loaded;
    }

    private AudioClip GetFallbackBlip()
    {
        if (_fallbackBlip != null)
        {
            return _fallbackBlip;
        }

        const int sampleRate = 44100;
        const float duration = 0.16f;
        const float frequency = 740f;

        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float attack = Mathf.Clamp01(t * 300f);
            float decay = Mathf.Exp(-t * 20f);
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * attack * decay * 0.6f;
        }

        _fallbackBlip = AudioClip.Create("SFX_PreviewBlip", sampleCount, 1, sampleRate, false);
        _fallbackBlip.SetData(data, 0);
        return _fallbackBlip;
    }
}
