using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Mengelola pemutaran BGM (backsound) lintas-scene secara otomatis dengan transisi crossfade halus.
/// Aset audio dimuat dari Resources/Audio/Backsound/.
/// </summary>
public class BgmManager : MonoBehaviour
{
    private const string ResourceFolder = "Audio/Backsound/";
    private const string VolumePrefKey = "BGM_Volume";
    private const string MutedPrefKey = "BGM_Muted";
    private const float DefaultVolume = 0.7f;

    private static readonly Dictionary<string, string> SceneTrackMap = new Dictionary<string, string>
    {
        { "MainMenu", "BGM_Epilog" },
        { "Opening", "BGM_Prolog_1A_11B" },
        { "Prolog", "BGM_Prolog_1A_11B" },
        { "Scene01", "BGM_Scene2" },
        { "Scene02", null },
        { "Scene03", "BGM_Scene4" },
        { "Scene04", "BGM_Scene6" },
        { "Scene05", null },
        { "Scene06", "BGM_Scene10A" },
        { "Scene07", "BGM_Scene10B" },
        { "EndingA", "BGM_EndingA" },
        { "EndingB", "BGM_EndingB" },
        { "EndingC", "BGM_EndingC" },
        { "Epilog", "BGM_Epilog" }
    };

    private static BgmManager _instance;

    private AudioSource _activeSource;
    private AudioSource _inactiveSource;
    private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();

    private Coroutine _fadeCoroutine;
    private string _activeTrackName;
    private bool _isStopping;
    private float _activeWeight;
    private float _inactiveWeight;

    private float _volume = DefaultVolume;
    private bool _isMuted;

    public static float Volume => EnsureInstance()._volume;
    public static bool IsMuted => EnsureInstance()._isMuted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        BgmManager mgr = EnsureInstance();
        mgr.ApplyTrackForScene(SceneManager.GetActiveScene().name);
    }

    private static BgmManager EnsureInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }

        GameObject go = new GameObject("BgmManager");
        _instance = go.AddComponent<BgmManager>();
        DontDestroyOnLoad(go);
        return _instance;
    }

    /// <summary>
    /// Memutar track BGM dari Resources/Audio/Backsound dengan transisi crossfade.
    /// Jika track yang sama sudah sedang diputar dan tidak sedang fade-out, pemutaran tidak di-restart.
    /// </summary>
    public static void PlayTrack(string trackName, float fadeDuration = 1.0f)
    {
        if (string.IsNullOrEmpty(trackName))
        {
            Stop(fadeDuration);
            return;
        }

        EnsureInstance().PlayTrackInternal(trackName, Mathf.Max(0f, fadeDuration));
    }

    /// <summary>
    /// Menghentikan BGM yang sedang berjalan dengan efek fade-out.
    /// </summary>
    public static void Stop(float fadeDuration = 1.0f)
    {
        if (_instance == null)
        {
            return;
        }

        _instance.StopInternal(Mathf.Max(0f, fadeDuration));
    }

    /// <summary>
    /// Mengatur master volume BGM (0..1) dan menyimpannya ke PlayerPrefs.
    /// </summary>
    public static void SetVolume(float volume)
    {
        BgmManager mgr = EnsureInstance();
        mgr._volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumePrefKey, mgr._volume);
        PlayerPrefs.Save();
        mgr.ApplySourceVolumes();
    }

    /// <summary>
    /// Mengatur status mute BGM dan menyimpannya ke PlayerPrefs.
    /// </summary>
    public static void SetMuted(bool muted)
    {
        BgmManager mgr = EnsureInstance();
        mgr._isMuted = muted;
        PlayerPrefs.SetInt(MutedPrefKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        mgr.ApplySourceVolumes();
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
        _isMuted = PlayerPrefs.GetInt(MutedPrefKey, 0) == 1;

        _activeSource = CreateBgmAudioSource("BgmSource_A");
        _inactiveSource = CreateBgmAudioSource("BgmSource_B");

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _instance = null;
        }
    }

    private AudioSource CreateBgmAudioSource(string sourceName)
    {
        GameObject child = new GameObject(sourceName);
        child.transform.SetParent(transform, false);

        AudioSource src = child.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = true;
        src.spatialBlend = 0f;
        src.volume = 0f;
        return src;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyTrackForScene(scene.name);
    }

    private void ApplyTrackForScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        if (SceneTrackMap.TryGetValue(sceneName, out string trackName))
        {
            if (string.IsNullOrEmpty(trackName))
            {
                StopInternal(1.0f);
            }
            else
            {
                PlayTrackInternal(trackName, 1.0f);
            }
        }
    }

    private void PlayTrackInternal(string trackName, float fadeDuration)
    {
        if (_activeTrackName == trackName && !_isStopping && _activeSource != null && _activeSource.isPlaying)
        {
            return;
        }

        AudioClip clip = LoadClip(trackName);
        if (clip == null)
        {
            Debug.LogWarning($"[BgmManager] AudioClip tidak ditemukan di Resources/{ResourceFolder}{trackName}");
            return;
        }

        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }

        _isStopping = false;

        // Jika track yang sama sedang fade-out di _activeSource, lanjutkan fade-in kembali
        if (_activeTrackName == trackName && _activeSource != null && _activeSource.clip == clip && _activeSource.isPlaying)
        {
            _fadeCoroutine = StartCoroutine(FadeWeightsRoutine(_activeWeight, 1f, _inactiveWeight, 0f, fadeDuration, stopInactiveAtEnd: true));
            return;
        }

        // Tukar peran source: source yang sebelumnya aktif dipindahkan ke _inactiveSource untuk di-fade-out
        AudioSource oldActive = _activeSource;
        float oldActiveWeight = _activeWeight;

        _activeSource = _inactiveSource;
        _inactiveSource = oldActive;
        _inactiveWeight = oldActiveWeight;

        _activeTrackName = trackName;
        _activeSource.clip = clip;
        _activeSource.time = 0f;
        _activeWeight = fadeDuration <= 0f ? 1f : 0f;
        ApplySourceVolumes();
        _activeSource.Play();

        if (fadeDuration <= 0f)
        {
            if (_inactiveSource != null && _inactiveSource.isPlaying)
            {
                _inactiveSource.Stop();
            }
            _inactiveWeight = 0f;
            ApplySourceVolumes();
            return;
        }

        _fadeCoroutine = StartCoroutine(FadeWeightsRoutine(0f, 1f, _inactiveWeight, 0f, fadeDuration, stopInactiveAtEnd: true));
    }

    private void StopInternal(float fadeDuration)
    {
        if ((_activeSource == null || !_activeSource.isPlaying) &&
            (_inactiveSource == null || !_inactiveSource.isPlaying))
        {
            _activeTrackName = null;
            _isStopping = false;
            return;
        }

        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }

        _isStopping = true;

        if (fadeDuration <= 0f)
        {
            FinishStopAll();
            return;
        }

        _fadeCoroutine = StartCoroutine(FadeOutAllRoutine(fadeDuration));
    }

    private IEnumerator FadeWeightsRoutine(
        float activeFrom,
        float activeTo,
        float inactiveFrom,
        float inactiveTo,
        float duration,
        bool stopInactiveAtEnd)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _activeWeight = Mathf.Lerp(activeFrom, activeTo, t);
            _inactiveWeight = Mathf.Lerp(inactiveFrom, inactiveTo, t);
            ApplySourceVolumes();
            yield return null;
        }

        _activeWeight = activeTo;
        _inactiveWeight = inactiveTo;
        ApplySourceVolumes();

        if (stopInactiveAtEnd && _inactiveSource != null && _inactiveSource.isPlaying)
        {
            _inactiveSource.Stop();
            _inactiveSource.clip = null;
        }

        _fadeCoroutine = null;
    }

    private IEnumerator FadeOutAllRoutine(float duration)
    {
        float startActive = _activeWeight;
        float startInactive = _inactiveWeight;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _activeWeight = Mathf.Lerp(startActive, 0f, t);
            _inactiveWeight = Mathf.Lerp(startInactive, 0f, t);
            ApplySourceVolumes();
            yield return null;
        }

        FinishStopAll();
        _fadeCoroutine = null;
    }

    private void FinishStopAll()
    {
        if (_activeSource != null)
        {
            _activeSource.Stop();
            _activeSource.clip = null;
        }

        if (_inactiveSource != null)
        {
            _inactiveSource.Stop();
            _inactiveSource.clip = null;
        }

        _activeWeight = 0f;
        _inactiveWeight = 0f;
        _activeTrackName = null;
        _isStopping = false;
        ApplySourceVolumes();
    }

    private void ApplySourceVolumes()
    {
        float master = _isMuted ? 0f : _volume;
        if (_activeSource != null)
        {
            _activeSource.volume = _activeWeight * master;
        }

        if (_inactiveSource != null)
        {
            _inactiveSource.volume = _inactiveWeight * master;
        }
    }

    private AudioClip LoadClip(string trackName)
    {
        if (_clipCache.TryGetValue(trackName, out AudioClip cached) && cached != null)
        {
            return cached;
        }

        AudioClip loaded = Resources.Load<AudioClip>(ResourceFolder + trackName);
        if (loaded != null)
        {
            _clipCache[trackName] = loaded;
        }

        return loaded;
    }
}
