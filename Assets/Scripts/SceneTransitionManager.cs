using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Mengelola transisi Fade Out -> Load Scene -> Fade In secara mulus di seluruh perpindahan scene.
/// Jika scene tujuan sudah memiliki objek FadeIn (FadeIn.anim), overlay otomatis menyerahkan
/// fase Fade In ke animasi scene tersebut tanpa kedipan (flicker) maupun double-fade.
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    private const float FadeOutDuration = 0.85f;
    private const float FadeInDuration = 1.0f;

    private static SceneTransitionManager _instance;

    private Canvas _overlayCanvas;
    private Image _fadeImage;
    private bool _isTransitioning;

    public static bool IsTransitioning => _instance != null && _instance._isTransitioning;

    /// <summary>
    /// Pindah ke scene tujuan dengan animasi Fade Out (hitam) lalu Fade In.
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        SceneTransitionManager manager = EnsureInstance();
        if (manager._isTransitioning)
        {
            return;
        }

        manager.StartCoroutine(manager.TransitionRoutine(sceneName));
    }

    private static SceneTransitionManager EnsureInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }

        GameObject go = new GameObject("SceneTransitionManager");
        _instance = go.AddComponent<SceneTransitionManager>();
        DontDestroyOnLoad(go);
        _instance.BuildOverlay();
        return _instance;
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
        BuildOverlay();
    }

    private void BuildOverlay()
    {
        if (_fadeImage != null)
        {
            return;
        }

        GameObject canvasGo = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        _overlayCanvas = canvasGo.GetComponent<Canvas>();
        _overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _overlayCanvas.sortingOrder = 9999;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject imgGo = new GameObject("FadeOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imgGo.transform.SetParent(canvasGo.transform, false);

        RectTransform rt = imgGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        _fadeImage = imgGo.GetComponent<Image>();
        _fadeImage.color = new Color(0f, 0f, 0f, 0f);
        _fadeImage.raycastTarget = false;
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        _isTransitioning = true;
        _fadeImage.raycastTarget = true;

        // 1. Fade Out (alpha 0 -> 1) dengan kurva halus (SmoothStep)
        yield return FadeAlpha(0f, 1f, FadeOutDuration);

        // 2. Muat scene tujuan saat layar tertutup penuh
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op != null)
        {
            while (!op.isDone)
            {
                yield return null;
            }
        }

        // Tunggu 1 frame agar Start() dan EventStarter() di scene baru sempat mengaktifkan FadeIn bawaan
        yield return null;

        // 3. Jika scene baru sudah menjalankan FadeIn.anim bawaan, serahkan langsung tanpa double-fade
        if (HasActiveSceneFadeIn())
        {
            SetAlpha(0f);
        }
        else
        {
            // Untuk scene tanpa FadeIn bawaan (mis. MainMenu), jalankan Fade In di sini
            yield return FadeAlpha(1f, 0f, FadeInDuration);
        }

        _fadeImage.raycastTarget = false;
        _isTransitioning = false;
    }

    private IEnumerator FadeAlpha(float from, float to, float duration)
    {
        float elapsed = 0f;
        SetAlpha(from);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = Mathf.SmoothStep(from, to, t);
            SetAlpha(eased);
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        if (_fadeImage != null)
        {
            _fadeImage.color = new Color(0f, 0f, 0f, alpha);
        }
    }

    private static bool HasActiveSceneFadeIn()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid())
        {
            return false;
        }

        foreach (GameObject root in activeScene.GetRootGameObjects())
        {
            Transform found = FindChildByName(root.transform, "FadeIn");
            if (found != null && found.gameObject.activeInHierarchy)
            {
                return true;
            }
        }

        return false;
    }

    private static Transform FindChildByName(Transform parent, string targetName)
    {
        if (parent.name == targetName)
        {
            return parent;
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform match = FindChildByName(parent.GetChild(i), targetName);
            if (match != null)
            {
                return match;
            }
        }

        return null;
    }
}
