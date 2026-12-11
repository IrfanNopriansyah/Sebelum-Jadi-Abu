using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Panel Options (Pengaturan) dengan slider volume Musik dan Efek Suara.
///
/// - Semua UI dibangun lewat kode (tanpa perlu menyusun Canvas manual), dengan warna senada
///   tema game: panel hijau hutan gelap + aksen amber/hijau.
/// - Otomatis menghubungkan tombol bernama "Options" di scene mana pun (mis. MainMenu),
///   jadi cukup copy script ini ke Assets/Scripts tanpa setting apa pun di Inspector.
/// - Volume Musik memakai BgmManager.SetVolume, volume Efek Suara memakai SfxManager.SetVolume.
///   Keduanya tersimpan otomatis (PlayerPrefs).
///
/// Dibuka lewat tombol "Options" atau tombol ESC di scene mana pun.
/// Bisa juga dari script lain:  OptionsMenu.Open();  /  OptionsMenu.Close();
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    // ====== Pengaturan yang mudah diubah ======
    private const string OptionsButtonName = "Options";   // nama GameObject tombol yang otomatis dihubungkan
    private const float DefaultMusicVolume = 0.7f;
    private const float DefaultSfxVolume = 0.8f;
    private const float FadeDuration = 0.15f;

    // ====== Warna tema: kartun ceria, senada tombol kayu "QUIT" dan hutan/langit di background ======
    private static readonly Color OverlayDim = new Color(0.04f, 0.14f, 0.18f, 0.55f);
    private static readonly Color PanelDark = new Color(0.62f, 0.38f, 0.21f, 1f);        // papan kayu
    private static readonly Color PanelSection = new Color(1f, 0.94f, 0.78f, 1f);        // kertas krem
    private static readonly Color BorderBrown = new Color(0.30f, 0.17f, 0.09f, 1f);      // cokelat tua (outline)
    private static readonly Color AccentAmber = new Color(0.97f, 0.62f, 0.18f, 1f);      // oranye cerah
    private static readonly Color AccentGreen = new Color(0.33f, 0.74f, 0.27f, 1f);      // hijau daun
    private static readonly Color AccentMuted = new Color(0.27f, 0.58f, 0.80f, 1f);      // biru langit
    private static readonly Color TitleColor = new Color(1f, 0.92f, 0.55f, 1f);          // kuning krem
    private static readonly Color SoftText = new Color(1f, 0.95f, 0.80f, 1f);
    private static readonly Color TextDark = new Color(0.30f, 0.17f, 0.09f, 1f);         // teks di atas kertas krem
    private static readonly Color TrackColor = new Color(0.36f, 0.22f, 0.12f, 1f);
    private static readonly Color HandleColor = new Color(1f, 0.98f, 0.90f, 1f);

    // Opsional: taruh TMP Font Asset game di Assets/Resources/Fonts/ dengan nama ini agar teks memakai font game
    private const string GameFontResource = "Fonts/GameFont SDF";
    private static TMP_FontAsset _gameFont;
    private static bool _gameFontLoaded;

    private const float PanelWidth = 1000f;
    private const float PanelHeight = 600f;

    private static OptionsMenu _instance;

    private GameObject _root;
    private CanvasGroup _canvasGroup;
    private Slider _musicSlider;
    private Slider _sfxSlider;
    private TMP_Text _musicPercent;
    private TMP_Text _sfxPercent;

    private Sprite _pillSprite;
    private Sprite _panelSprite;

    private Coroutine _fadeRoutine;
    private GameObject _spawnedEventSystem;
    private bool _isOpen;

    public static bool IsOpen => _instance != null && _instance._isOpen;

    // ============================================================
    //  API publik
    // ============================================================

    public static void Open()
    {
        EnsureInstance().OpenInternal();
    }

    public static void Close()
    {
        if (_instance != null)
        {
            _instance.CloseInternal(false);
        }
    }

    // ============================================================
    //  Bootstrap & hook tombol
    // ============================================================

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInstance();
        HookOptionsButtons(SceneManager.GetActiveScene());
    }

    private static OptionsMenu EnsureInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }

        GameObject go = new GameObject("OptionsMenu");
        _instance = go.AddComponent<OptionsMenu>();
        DontDestroyOnLoad(go);
        return _instance;
    }

    private static void HookOptionsButtons(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded)
        {
            return;
        }

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Button[] buttons = root.GetComponentsInChildren<Button>(true);
            foreach (Button button in buttons)
            {
                if (string.Equals(button.gameObject.name, OptionsButtonName, System.StringComparison.OrdinalIgnoreCase))
                {
                    button.onClick.RemoveListener(Open);
                    button.onClick.AddListener(Open);
                }
            }
        }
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

        BuildUI();
        _root.SetActive(false);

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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CloseInternal(true);
        HookOptionsButtons(scene);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        // ESC membuka/menutup Options di semua scene (MainMenu maupun saat bermain)
        if (_isOpen)
        {
            CloseInternal(false);
        }
        else if (!SceneTransitionManager.IsTransitioning)
        {
            OpenInternal();
        }
    }

    // ============================================================
    //  Buka / tutup
    // ============================================================

    private void OpenInternal()
    {
        if (_isOpen)
        {
            return;
        }

        EnsureEventSystem();
        SyncSlidersFromSettings();

        bool wasHidden = !_root.activeSelf;
        _root.SetActive(true);
        if (wasHidden)
        {
            _canvasGroup.alpha = 0f;
        }

        _isOpen = true;
        StartFade(1f, false);
    }

    private void CloseInternal(bool instant)
    {
        if (!_isOpen && !_root.activeSelf)
        {
            return;
        }

        _isOpen = false;

        if (instant)
        {
            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
                _fadeRoutine = null;
            }

            _canvasGroup.alpha = 0f;
            _root.SetActive(false);
            ReleaseEventSystem();
            return;
        }

        SfxManager.PlayClick();
        StartFade(0f, true);
    }

    private void StartFade(float targetAlpha, bool deactivateAtEnd)
    {
        if (_fadeRoutine != null)
        {
            StopCoroutine(_fadeRoutine);
        }

        _fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha, deactivateAtEnd));
    }

    private IEnumerator FadeRoutine(float targetAlpha, bool deactivateAtEnd)
    {
        float startAlpha = _canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < FadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / FadeDuration));
            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;

        if (deactivateAtEnd)
        {
            _root.SetActive(false);
            ReleaseEventSystem();
        }

        _fadeRoutine = null;
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null || FindObjectOfType<EventSystem>() != null)
        {
            return;
        }

        _spawnedEventSystem = new GameObject("EventSystem (Options)", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private void ReleaseEventSystem()
    {
        if (_spawnedEventSystem != null)
        {
            Destroy(_spawnedEventSystem);
            _spawnedEventSystem = null;
        }
    }

    // ============================================================
    //  Logika slider
    // ============================================================

    private void SyncSlidersFromSettings()
    {
        float music = BgmManager.Volume;
        float sfx = SfxManager.Volume;

        _musicSlider.SetValueWithoutNotify(music);
        _sfxSlider.SetValueWithoutNotify(sfx);
        UpdatePercentLabel(_musicPercent, music);
        UpdatePercentLabel(_sfxPercent, sfx);
    }

    private void OnMusicSliderChanged(float value)
    {
        BgmManager.SetVolume(value);
        UpdatePercentLabel(_musicPercent, value);
    }

    private void OnSfxSliderChanged(float value)
    {
        SfxManager.SetVolume(value);
        UpdatePercentLabel(_sfxPercent, value);
    }

    private void OnResetClicked()
    {
        _musicSlider.value = DefaultMusicVolume;
        _sfxSlider.value = DefaultSfxVolume;
        SfxManager.PlayPreview();
    }

    private static void UpdatePercentLabel(TMP_Text label, float value)
    {
        label.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ============================================================
    //  Membangun UI
    // ============================================================

    private void BuildUI()
    {
        _pillSprite = CreateRoundedSprite(32, 16);
        _panelSprite = CreateRoundedSprite(64, 24);

        // Canvas (di bawah overlay fade SceneTransitionManager yang sortingOrder-nya 9999)
        _root = new GameObject("OptionsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        _root.layer = 5;
        _root.transform.SetParent(transform, false);

        Canvas canvas = _root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9000;

        CanvasScaler scaler = _root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        _canvasGroup = _root.GetComponent<CanvasGroup>();

        // Latar gelap (menghalangi klik ke belakang)
        GameObject dim = CreateUI("Dim", _root.transform);
        Stretch(dim.GetComponent<RectTransform>());
        Image dimImage = dim.AddComponent<Image>();
        dimImage.color = OverlayDim;
        dimImage.raycastTarget = true;

        // Bingkai amber + panel gelap
        GameObject border = CreateUI("PanelBorder", dim.transform);
        RectTransform borderRt = border.GetComponent<RectTransform>();
        borderRt.anchorMin = borderRt.anchorMax = new Vector2(0.5f, 0.5f);
        borderRt.pivot = new Vector2(0.5f, 0.5f);
        borderRt.sizeDelta = new Vector2(PanelWidth, PanelHeight);
        Image borderImage = border.AddComponent<Image>();
        borderImage.sprite = _panelSprite;
        borderImage.type = Image.Type.Sliced;
        borderImage.color = BorderBrown;

        GameObject panel = CreateUI("Panel", border.transform);
        Stretch(panel.GetComponent<RectTransform>(), 8f, 8f);
        Image panelImage = panel.AddComponent<Image>();
        panelImage.sprite = _panelSprite;
        panelImage.type = Image.Type.Sliced;
        panelImage.color = PanelDark;

        // Judul
        TMP_Text title = CreateTMP("Title", panel.transform, "PENGATURAN", 52, FontStyles.Bold, TextAlignmentOptions.Center, TitleColor);
        PlaceTopRow(title.rectTransform, 40f, 40f, 30f, 80f);
        ApplyTextOutline(title, 0.28f);

        GameObject divider = CreateUI("Divider", panel.transform);
        PlaceTopRow(divider.GetComponent<RectTransform>(), 60f, 60f, 118f, 5f);
        Image dividerImage = divider.AddComponent<Image>();
        dividerImage.color = BorderBrown;
        dividerImage.raycastTarget = false;

        // Baris slider
        BuildSliderRow(panel.transform, "Musik", 150f, AccentGreen, out _musicSlider, out _musicPercent);
        BuildSliderRow(panel.transform, "Efek Suara", 270f, AccentAmber, out _sfxSlider, out _sfxPercent);

        _musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        _sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);

        // Saat slider Efek Suara dilepas, bunyikan suara contoh supaya level volumenya terdengar
        EventTrigger trigger = _sfxSlider.gameObject.AddComponent<EventTrigger>();
        EventTrigger.Entry releaseEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        releaseEntry.callback.AddListener(_ => SfxManager.PlayPreview());
        trigger.triggers.Add(releaseEntry);

        // Petunjuk kecil
        TMP_Text hint = CreateTMP("Hint", panel.transform, "Geser slider untuk mengatur volume.  Tekan ESC untuk menutup.", 24, FontStyles.Italic, TextAlignmentOptions.Center, SoftText);
        PlaceTopRow(hint.rectTransform, 40f, 40f, 395f, 40f);

        // Tombol bawah
        CreateButton("ResetButton", panel.transform, "Atur Ulang", AccentAmber, new Vector2(-170f, 45f), OnResetClicked);
        CreateButton("CloseButton", panel.transform, "Tutup", AccentGreen, new Vector2(170f, 45f), () => CloseInternal(false));
    }

    private void BuildSliderRow(Transform parent, string labelText, float topY, Color fillColor, out Slider slider, out TMP_Text percentLabel)
    {
        const float rowHeight = 90f;

        // Kartu latar baris
        GameObject card = CreateUI(labelText + "Row", parent);
        PlaceTopRow(card.GetComponent<RectTransform>(), 40f, 40f, topY, rowHeight);
        Image cardImage = card.AddComponent<Image>();
        cardImage.sprite = _pillSprite;
        cardImage.type = Image.Type.Sliced;
        cardImage.color = PanelSection;
        cardImage.raycastTarget = false;
        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = BorderBrown;
        cardOutline.effectDistance = new Vector2(3f, -3f);

        TMP_Text label = CreateTMP("Label", parent, labelText, 36, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, TextDark, false);
        PlaceTopRow(label.rectTransform, 75f, PanelWidth - 75f - 270f, topY, rowHeight);

        slider = CreateSlider(parent, labelText + "Slider", fillColor);
        PlaceTopRow(slider.GetComponent<RectTransform>(), 360f, 190f, topY + 21f, 48f);

        percentLabel = CreateTMP("Percent", parent, "100%", 34, FontStyles.Bold, TextAlignmentOptions.Center, TextDark, false);
        PlaceTopRow(percentLabel.rectTransform, PanelWidth - 190f + 10f, 55f, topY, rowHeight);
    }

    private Slider CreateSlider(Transform parent, string name, Color fillColor)
    {
        GameObject root = CreateUI(name, parent);
        Slider slider = root.AddComponent<Slider>();

        // Area klik transparan supaya slider mudah ditekan
        Image hitArea = root.AddComponent<Image>();
        hitArea.color = new Color(1f, 1f, 1f, 0f);

        // Track
        GameObject background = CreateUI("Background", root.transform);
        RectTransform bgRt = background.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.5f);
        bgRt.anchorMax = new Vector2(1f, 0.5f);
        bgRt.offsetMin = new Vector2(0f, -9f);
        bgRt.offsetMax = new Vector2(0f, 9f);
        Image bgImage = background.AddComponent<Image>();
        bgImage.sprite = _pillSprite;
        bgImage.type = Image.Type.Sliced;
        bgImage.color = TrackColor;

        // Isi (fill)
        GameObject fillArea = CreateUI("Fill Area", root.transform);
        RectTransform fillAreaRt = fillArea.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0f, 0.5f);
        fillAreaRt.anchorMax = new Vector2(1f, 0.5f);
        fillAreaRt.offsetMin = new Vector2(0f, -9f);
        fillAreaRt.offsetMax = new Vector2(0f, 9f);

        GameObject fill = CreateUI("Fill", fillArea.transform);
        RectTransform fillRt = fill.GetComponent<RectTransform>();
        Stretch(fillRt);
        Image fillImage = fill.AddComponent<Image>();
        fillImage.sprite = _pillSprite;
        fillImage.type = Image.Type.Sliced;
        fillImage.color = fillColor;
        fillImage.raycastTarget = false;

        // Gagang (handle)
        GameObject slideArea = CreateUI("Handle Slide Area", root.transform);
        RectTransform slideAreaRt = slideArea.GetComponent<RectTransform>();
        slideAreaRt.anchorMin = new Vector2(0f, 0.5f);
        slideAreaRt.anchorMax = new Vector2(1f, 0.5f);
        slideAreaRt.offsetMin = new Vector2(18f, -20f);
        slideAreaRt.offsetMax = new Vector2(-18f, 20f);

        GameObject handle = CreateUI("Handle", slideArea.transform);
        RectTransform handleRt = handle.GetComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(40f, 0f);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.sprite = _pillSprite;
        handleImage.type = Image.Type.Sliced;
        handleImage.color = HandleColor;

        Outline handleOutline = handle.AddComponent<Outline>();
        handleOutline.effectColor = BorderBrown;
        handleOutline.effectDistance = new Vector2(3f, -3f);

        slider.fillRect = fillRt;
        slider.handleRect = handleRt;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = 1f;

        return slider;
    }

    private Button CreateButton(string name, Transform parent, string label, Color color, Vector2 anchoredPos, UnityAction onClick)
    {
        GameObject go = CreateUI(name, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(300f, 76f);

        Image image = go.AddComponent<Image>();
        image.sprite = _pillSprite;
        image.type = Image.Type.Sliced;
        image.color = color;

        Outline buttonOutline = go.AddComponent<Outline>();
        buttonOutline.effectColor = BorderBrown;
        buttonOutline.effectDistance = new Vector2(3f, -3f);

        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
        colors.selectedColor = colors.normalColor;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        TMP_Text text = CreateTMP("Label", go.transform, label, 32, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        Stretch(text.rectTransform, 14f, 6f);
        ApplyTextOutline(text, 0.22f);

        button.onClick.AddListener(onClick);
        return button;
    }

    // ============================================================
    //  Helper UI
    // ============================================================

    private static GameObject CreateUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5; // UI
        go.transform.SetParent(parent, false);
        return go;
    }

    private static TMP_Text CreateTMP(string name, Transform parent, string text, float size, FontStyles style, TextAlignmentOptions align, Color color, bool unused = false)
    {
        GameObject go = CreateUI(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (!_gameFontLoaded)
        {
            _gameFont = Resources.Load<TMP_FontAsset>(GameFontResource);
            _gameFontLoaded = true;
        }

        if (_gameFont != null)
        {
            tmp.font = _gameFont;
        }

        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.color = color;
        tmp.enableWordWrapping = false;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void ApplyTextOutline(TMP_Text text, float width)
    {
        text.outlineWidth = width;
        text.outlineColor = (Color32)BorderBrown;
    }

    private static void Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
    }

    /// <summary>
    /// Menempatkan elemen sebagai "baris" yang melebar horizontal dan menempel ke atas panel.
    /// left/right = jarak dari tepi kiri/kanan, topY = jarak dari atas panel.
    /// </summary>
    private static void PlaceTopRow(RectTransform rt, float left, float right, float topY, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(left, -(topY + height));
        rt.offsetMax = new Vector2(-right, -topY);
    }

    /// <summary>
    /// Membuat sprite kotak membulat (9-slice) secara prosedural, jadi tidak butuh file gambar tambahan.
    /// </summary>
    private static Sprite CreateRoundedSprite(int size, int radius)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float dx = Mathf.Max(radius - px, px - (size - radius), 0f);
                float dy = Mathf.Max(radius - py, py - (size - radius), 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius));
    }
}
