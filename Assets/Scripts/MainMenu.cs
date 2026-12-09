using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MainMenu : MonoBehaviour
{
    private const string DefaultVideoResourcePath = "Video/MainMenu_BG";
    private const float FirstFrameWaitTimeout = 0.5f;
    private const float RevealFadeDuration = 0.25f;

    [Header("Background Video (Opsional - otomatis muat Resources/Video/MainMenu_BG jika kosong)")]
    [SerializeField] private VideoClip backgroundVideo;

    private RawImage _videoRawImage;
    private RenderTexture _renderTexture;
    private VideoPlayer _videoPlayer;
    private Coroutine _revealCoroutine;

    private void Start()
    {
        SetupBackgroundVideo();
    }

    private void OnDestroy()
    {
        if (_revealCoroutine != null)
        {
            StopCoroutine(_revealCoroutine);
            _revealCoroutine = null;
        }

        if (_videoPlayer != null)
        {
            _videoPlayer.prepareCompleted -= OnVideoPrepared;
            _videoPlayer.errorReceived -= OnVideoError;
            if (_videoPlayer.isPlaying)
            {
                _videoPlayer.Stop();
            }
            _videoPlayer.targetTexture = null;
        }

        if (_videoRawImage != null)
        {
            _videoRawImage.texture = null;
        }

        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
            _renderTexture = null;
        }
    }

    private void SetupBackgroundVideo()
    {
        VideoClip resolvedClip = backgroundVideo != null
            ? backgroundVideo
            : Resources.Load<VideoClip>(DefaultVideoResourcePath);

        if (resolvedClip == null)
        {
            return;
        }

        Canvas sceneCanvas = FindSceneCanvas();
        if (sceneCanvas == null)
        {
            return;
        }

        int width = resolvedClip.width > 0 ? (int)resolvedClip.width : 1920;
        int height = resolvedClip.height > 0 ? (int)resolvedClip.height : 1080;

        GameObject videoGo = new GameObject(
            "VideoBackground",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(RawImage),
            typeof(AspectRatioFitter));
        videoGo.layer = 5; // UI
        videoGo.transform.SetParent(sceneCanvas.transform, false);

        Transform staticBg = sceneCanvas.transform.Find("Background");
        int targetSiblingIndex = staticBg != null ? staticBg.GetSiblingIndex() + 1 : 0;
        videoGo.transform.SetSiblingIndex(targetSiblingIndex);

        RectTransform rt = videoGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        AspectRatioFitter fitter = videoGo.GetComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = (float)width / height;

        _renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        _renderTexture.Create();

        _videoRawImage = videoGo.GetComponent<RawImage>();
        _videoRawImage.texture = _renderTexture;
        _videoRawImage.color = new Color(1f, 1f, 1f, 0f);
        _videoRawImage.raycastTarget = false;

        _videoPlayer = videoGo.AddComponent<VideoPlayer>();
        _videoPlayer.playOnAwake = false;
        _videoPlayer.isLooping = true;
        _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        _videoPlayer.targetTexture = _renderTexture;
        _videoPlayer.aspectRatio = VideoAspectRatio.Stretch;
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        _videoPlayer.skipOnDrop = true;
        _videoPlayer.waitForFirstFrame = true;
        _videoPlayer.source = VideoSource.VideoClip;
        _videoPlayer.clip = resolvedClip;

        _videoPlayer.prepareCompleted += OnVideoPrepared;
        _videoPlayer.errorReceived += OnVideoError;
        _videoPlayer.Prepare();
    }

    private Canvas FindSceneCanvas()
    {
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            Canvas canvas = root.GetComponentInChildren<Canvas>(true);
            if (canvas != null)
            {
                return canvas;
            }
        }

        return null;
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        if (vp == null)
        {
            return;
        }

        vp.Play();
        if (_revealCoroutine != null)
        {
            StopCoroutine(_revealCoroutine);
        }
        _revealCoroutine = StartCoroutine(RevealVideoRoutine(vp));
    }

    private void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogWarning($"[MainMenu] Gagal memutar video background: {message}");
        if (_videoRawImage != null)
        {
            _videoRawImage.gameObject.SetActive(false);
        }
    }

    private IEnumerator RevealVideoRoutine(VideoPlayer vp)
    {
        float waitElapsed = 0f;
        while (waitElapsed < FirstFrameWaitTimeout && vp != null && !(vp.isPlaying && vp.frame >= 0))
        {
            waitElapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (_videoRawImage == null)
        {
            _revealCoroutine = null;
            yield break;
        }

        float fadeElapsed = 0f;
        while (fadeElapsed < RevealFadeDuration)
        {
            fadeElapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(fadeElapsed / RevealFadeDuration);
            _videoRawImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        _videoRawImage.color = Color.white;
        _revealCoroutine = null;
    }

    public void PlayGame()
    {
        GameProgressManager.Instance.ResetAllProgress();
        SceneTransitionManager.LoadScene("Opening");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
