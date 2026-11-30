using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Membangun seluruh UI Mini-Game Inspeksi Hutan & Kuis secara rapi di bawah Canvas dan Background.
/// </summary>
public static class ForestInspectionUIBuilder
{
    public class UIRefs
    {
        public GameObject HotspotRoot;
        public List<ForestHotspotItem> Hotspots = new List<ForestHotspotItem>();

        public GameObject HudPanel;
        public TMP_Text HudProgressText;
        public Button StartQuizButton;
        public TMP_Text StartQuizButtonText;

        public GameObject InfoModal;
        public TMP_Text InfoCategoryText;
        public TMP_Text InfoTitleText;
        public TMP_Text InfoSubtitleText;
        public TMP_Text InfoDescriptionText;
        public TMP_Text InfoRoleText;
        public TMP_Text InfoImpactText;
        public Button InfoCloseButton;

        public GameObject QuizModal;
        public TMP_Text QuizHeaderText;
        public TMP_Text QuizScoreText;
        public TMP_Text QuizQuestionText;
        public Button[] QuizOptionButtons = new Button[4];
        public Image[] QuizOptionImages = new Image[4];
        public TMP_Text[] QuizOptionTexts = new TMP_Text[4];
        public GameObject QuizFeedbackBox;
        public Image QuizFeedbackBg;
        public TMP_Text QuizFeedbackTitle;
        public TMP_Text QuizFeedbackBody;
        public Button QuizNextButton;
        public TMP_Text QuizNextButtonText;

        public GameObject SummaryModal;
        public TMP_Text SummaryBadgeText;
        public TMP_Text SummaryStatsText;
        public TMP_Text SummaryMessageText;
        public Button SummaryExploreButton;
        public Button SummaryContinueButton;
    }

    private static readonly Color PanelDark = new Color(0.08f, 0.13f, 0.10f, 0.95f);
    private static readonly Color PanelSection = new Color(0.13f, 0.21f, 0.16f, 0.95f);
    private static readonly Color OverlayDim = new Color(0f, 0f, 0f, 0.68f);
    private static readonly Color AccentAmber = new Color(0.84f, 0.49f, 0.19f, 1f);
    private static readonly Color AccentGreen = new Color(0.18f, 0.56f, 0.32f, 1f);
    private static readonly Color AccentMuted = new Color(0.32f, 0.36f, 0.34f, 0.9f);

    public static UIRefs BuildAll(
        Transform canvasTransform,
        Transform backgroundTransform,
        List<ForestInspectableItem> items,
        Sprite buttonSprite,
        Action<ForestHotspotItem> onHotspotClicked)
    {
        UIRefs refs = new UIRefs();

        // 1. Hotspots container under Background so normalized anchors align 1:1 with Scene02.png
        Transform hotspotParent = backgroundTransform != null ? backgroundTransform : canvasTransform;
        GameObject hotspotRoot = CreateUIObject("ForestHotspots", hotspotParent);
        StretchFull(hotspotRoot.GetComponent<RectTransform>());
        refs.HotspotRoot = hotspotRoot;

        Sprite circleSprite = CreateCircleSprite(64);

        foreach (ForestInspectableItem item in items)
        {
            ForestHotspotItem hotspot = CreateHotspot(hotspotRoot.transform, item, circleSprite, onHotspotClicked);
            refs.Hotspots.Add(hotspot);
        }

        // 2. Top-left Inspection HUD (avoids top-right Menu button)
        BuildHud(canvasTransform, buttonSprite, refs);

        // 3. Info Card Modal
        BuildInfoModal(canvasTransform, buttonSprite, refs);

        // 4. Quiz Modal
        BuildQuizModal(canvasTransform, buttonSprite, refs);

        // 5. Summary Modal
        BuildSummaryModal(canvasTransform, buttonSprite, refs);

        // Ensure Menu button (if any) stays accessible above hotspots but below modals if desired
        return refs;
    }

    private static ForestHotspotItem CreateHotspot(
        Transform parent,
        ForestInspectableItem item,
        Sprite circleSprite,
        Action<ForestHotspotItem> onHotspotClicked)
    {
        GameObject go = CreateUIObject("Hotspot_" + item.id, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(item.normalizedRect.x, item.normalizedRect.y);
        rt.anchorMax = new Vector2(item.normalizedRect.x + item.normalizedRect.width, item.normalizedRect.y + item.normalizedRect.height);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Invisible clickable area
        Image hitArea = go.AddComponent<Image>();
        hitArea.color = new Color(1f, 1f, 1f, 0f);
        hitArea.raycastTarget = true;

        Button btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;

        // Center circular badge (? / ✓)
        GameObject badge = CreateUIObject("Badge", go.transform);
        RectTransform badgeRt = badge.GetComponent<RectTransform>();
        badgeRt.anchorMin = new Vector2(0.5f, 0.5f);
        badgeRt.anchorMax = new Vector2(0.5f, 0.5f);
        badgeRt.sizeDelta = new Vector2(52f, 52f);
        badgeRt.anchoredPosition = Vector2.zero;

        Image badgeBg = badge.AddComponent<Image>();
        badgeBg.sprite = circleSprite;
        badgeBg.color = AccentAmber;
        badgeBg.raycastTarget = false;

        Outline badgeOutline = badge.AddComponent<Outline>();
        badgeOutline.effectColor = new Color(1f, 1f, 1f, 0.9f);
        badgeOutline.effectDistance = new Vector2(2f, -2f);

        TMP_Text badgeLabel = CreateTMP("Symbol", badge.transform, "?", 28, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(badgeLabel.rectTransform);
        badgeLabel.raycastTarget = false;

        // Hover Tooltip
        GameObject tooltip = CreateUIObject("Tooltip", badge.transform);
        RectTransform tipRt = tooltip.GetComponent<RectTransform>();
        tipRt.anchorMin = new Vector2(0.5f, 1f);
        tipRt.anchorMax = new Vector2(0.5f, 1f);
        tipRt.pivot = new Vector2(0.5f, 0f);
        tipRt.anchoredPosition = new Vector2(0f, 10f);
        tipRt.sizeDelta = new Vector2(260f, 40f);

        Image tipBg = tooltip.AddComponent<Image>();
        tipBg.color = new Color(0.06f, 0.10f, 0.08f, 0.92f);
        tipBg.raycastTarget = false;

        TMP_Text tipText = CreateTMP("Label", tooltip.transform, item.displayName, 22, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(tipText.rectTransform, 8f, 4f);
        tipText.raycastTarget = false;

        ForestHotspotItem hotspot = go.AddComponent<ForestHotspotItem>();
        hotspot.Initialize(item, badgeRt, badgeBg, badgeLabel, tooltip, onHotspotClicked);
        return hotspot;
    }

    private static void BuildHud(Transform canvasTransform, Sprite buttonSprite, UIRefs refs)
    {
        GameObject hud = CreateUIObject("InspectionHUD", canvasTransform);
        RectTransform hudRt = hud.GetComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0f, 1f);
        hudRt.anchorMax = new Vector2(0f, 1f);
        hudRt.pivot = new Vector2(0f, 1f);
        hudRt.anchoredPosition = new Vector2(32f, -28f);
        hudRt.sizeDelta = new Vector2(1020f, 104f);

        Image bg = hud.AddComponent<Image>();
        bg.color = new Color(0.06f, 0.11f, 0.08f, 0.88f);

        Outline outline = hud.AddComponent<Outline>();
        outline.effectColor = new Color(0.84f, 0.49f, 0.19f, 0.7f);
        outline.effectDistance = new Vector2(2f, -2f);

        TMP_Text title = CreateTMP("Title", hud.transform, "INSPEKSI HUTAN — Klik satwa, pohon, & sungai untuk mengamati", 24, FontStyles.Bold, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.55f));
        title.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        title.rectTransform.anchorMax = new Vector2(0.68f, 1f);
        title.rectTransform.offsetMin = new Vector2(22f, 2f);
        title.rectTransform.offsetMax = new Vector2(-10f, -10f);

        TMP_Text progress = CreateTMP("Progress", hud.transform, "Diinspeksi: 0 / 11 (Minimal 5 untuk membuka Kuis)", 22, FontStyles.Normal, TextAlignmentOptions.Left, Color.white);
        progress.rectTransform.anchorMin = new Vector2(0f, 0f);
        progress.rectTransform.anchorMax = new Vector2(0.68f, 0.5f);
        progress.rectTransform.offsetMin = new Vector2(22f, 10f);
        progress.rectTransform.offsetMax = new Vector2(-10f, -2f);

        Button quizBtn = CreateStyledButton("StartQuizButton", hud.transform, "Mulai Kuis (0/5)", buttonSprite, AccentMuted, 24, out TMP_Text quizBtnText);
        RectTransform qRt = quizBtn.GetComponent<RectTransform>();
        qRt.anchorMin = new Vector2(0.70f, 0.16f);
        qRt.anchorMax = new Vector2(0.98f, 0.84f);
        qRt.offsetMin = Vector2.zero;
        qRt.offsetMax = Vector2.zero;

        refs.HudPanel = hud;
        refs.HudProgressText = progress;
        refs.StartQuizButton = quizBtn;
        refs.StartQuizButtonText = quizBtnText;
    }

    private static void BuildInfoModal(Transform canvasTransform, Sprite buttonSprite, UIRefs refs)
    {
        GameObject overlay = CreateOverlay("InfoCardModal", canvasTransform);

        GameObject card = CreateUIObject("Card", overlay.transform);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(1060f, 720f);
        cardRt.anchoredPosition = Vector2.zero;

        Image cardBg = card.AddComponent<Image>();
        cardBg.color = PanelDark;
        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = AccentAmber;
        cardOutline.effectDistance = new Vector2(3f, -3f);

        // Category pill
        GameObject pill = CreateUIObject("CategoryPill", card.transform);
        RectTransform pillRt = pill.GetComponent<RectTransform>();
        pillRt.anchorMin = new Vector2(0f, 1f);
        pillRt.anchorMax = new Vector2(0f, 1f);
        pillRt.pivot = new Vector2(0f, 1f);
        pillRt.anchoredPosition = new Vector2(40f, -34f);
        pillRt.sizeDelta = new Vector2(220f, 40f);
        pill.AddComponent<Image>().color = AccentGreen;

        TMP_Text catText = CreateTMP("CategoryText", pill.transform, "SATWA", 20, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(catText.rectTransform);

        // Title & Subtitle
        TMP_Text title = CreateTMP("Title", card.transform, "Nama Objek", 42, FontStyles.Bold, TextAlignmentOptions.Left, Color.white);
        SetTopAnchored(title.rectTransform, 40f, -86f, 980f, 54f);

        TMP_Text subtitle = CreateTMP("Subtitle", card.transform, "Subjudul", 24, FontStyles.Italic, TextAlignmentOptions.Left, new Color(0.85f, 0.92f, 0.85f));
        SetTopAnchored(subtitle.rectTransform, 40f, -140f, 980f, 36f);

        // Description
        TMP_Text desc = CreateTMP("Description", card.transform, "Deskripsi...", 26, FontStyles.Normal, TextAlignmentOptions.TopLeft, Color.white);
        SetTopAnchored(desc.rectTransform, 40f, -190f, 980f, 130f);

        // Ecological Role Box
        GameObject roleBox = CreateUIObject("RoleBox", card.transform);
        SetTopAnchored(roleBox.GetComponent<RectTransform>(), 40f, -334f, 980f, 125f);
        roleBox.AddComponent<Image>().color = PanelSection;

        TMP_Text roleLabel = CreateTMP("RoleLabel", roleBox.transform, "PERAN DI EKOSISTEM HUTAN", 20, FontStyles.Bold, TextAlignmentOptions.Left, new Color(0.55f, 0.92f, 0.65f));
        SetTopAnchored(roleLabel.rectTransform, 20f, -12f, 940f, 28f);

        TMP_Text roleText = CreateTMP("RoleText", roleBox.transform, "...", 24, FontStyles.Normal, TextAlignmentOptions.TopLeft, Color.white);
        SetTopAnchored(roleText.rectTransform, 20f, -44f, 940f, 74f);

        // Karhutla Impact Box
        GameObject impactBox = CreateUIObject("ImpactBox", card.transform);
        SetTopAnchored(impactBox.GetComponent<RectTransform>(), 40f, -474f, 980f, 125f);
        impactBox.AddComponent<Image>().color = new Color(0.24f, 0.11f, 0.10f, 0.95f);

        TMP_Text impactLabel = CreateTMP("ImpactLabel", impactBox.transform, "ANCAMAN JIKA TERJADI KARHUTLA", 20, FontStyles.Bold, TextAlignmentOptions.Left, new Color(1f, 0.65f, 0.45f));
        SetTopAnchored(impactLabel.rectTransform, 20f, -12f, 940f, 28f);

        TMP_Text impactText = CreateTMP("ImpactText", impactBox.transform, "...", 24, FontStyles.Normal, TextAlignmentOptions.TopLeft, Color.white);
        SetTopAnchored(impactText.rectTransform, 20f, -44f, 940f, 74f);

        // Close Button
        Button closeBtn = CreateStyledButton("CloseInfoButton", card.transform, "Tutup & Lanjut Inspeksi", buttonSprite, AccentAmber, 26, out _);
        RectTransform cRt = closeBtn.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0f);
        cRt.anchorMax = new Vector2(0.5f, 0f);
        cRt.pivot = new Vector2(0.5f, 0f);
        cRt.anchoredPosition = new Vector2(0f, 30f);
        cRt.sizeDelta = new Vector2(420f, 68f);

        refs.InfoModal = overlay;
        refs.InfoCategoryText = catText;
        refs.InfoTitleText = title;
        refs.InfoSubtitleText = subtitle;
        refs.InfoDescriptionText = desc;
        refs.InfoRoleText = roleText;
        refs.InfoImpactText = impactText;
        refs.InfoCloseButton = closeBtn;
    }

    private static void BuildQuizModal(Transform canvasTransform, Sprite buttonSprite, UIRefs refs)
    {
        GameObject overlay = CreateOverlay("QuizModal", canvasTransform);

        GameObject card = CreateUIObject("Card", overlay.transform);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(1260f, 880f);
        cardRt.anchoredPosition = Vector2.zero;

        card.AddComponent<Image>().color = PanelDark;
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = AccentAmber;
        outline.effectDistance = new Vector2(3f, -3f);

        TMP_Text header = CreateTMP("Header", card.transform, "KUIS WAWASAN RIMBA  •  Soal 1 / 4", 26, FontStyles.Bold, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.55f));
        SetTopAnchored(header.rectTransform, 44f, -32f, 780f, 40f);

        TMP_Text score = CreateTMP("Score", card.transform, "Benar: 0", 26, FontStyles.Bold, TextAlignmentOptions.Right, new Color(0.55f, 0.92f, 0.65f));
        RectTransform sRt = score.rectTransform;
        sRt.anchorMin = new Vector2(1f, 1f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.pivot = new Vector2(1f, 1f);
        sRt.anchoredPosition = new Vector2(-44f, -32f);
        sRt.sizeDelta = new Vector2(300f, 40f);

        TMP_Text question = CreateTMP("Question", card.transform, "Pertanyaan...", 29, FontStyles.Bold, TextAlignmentOptions.TopLeft, Color.white);
        SetTopAnchored(question.rectTransform, 44f, -86f, 1172f, 136f);

        // 4 Option Buttons
        float startY = -238f;
        float btnHeight = 84f;
        float spacing = 14f;

        for (int i = 0; i < 4; i++)
        {
            Button optBtn = CreateStyledButton("Option_" + i, card.transform, "Opsi " + i, buttonSprite, PanelSection, 24, out TMP_Text optText);
            RectTransform oRt = optBtn.GetComponent<RectTransform>();
            SetTopAnchored(oRt, 44f, startY - i * (btnHeight + spacing), 1172f, btnHeight);
            optText.alignment = TextAlignmentOptions.MidlineLeft;
            optText.rectTransform.offsetMin = new Vector2(24f, 6f);
            optText.rectTransform.offsetMax = new Vector2(-24f, -6f);

            refs.QuizOptionButtons[i] = optBtn;
            refs.QuizOptionImages[i] = optBtn.GetComponent<Image>();
            refs.QuizOptionTexts[i] = optText;
        }

        // Feedback / Info Edukasi Pop-up Box
        GameObject fbBox = CreateUIObject("FeedbackBox", card.transform);
        SetTopAnchored(fbBox.GetComponent<RectTransform>(), 44f, -636f, 1172f, 132f);
        Image fbBg = fbBox.AddComponent<Image>();
        fbBg.color = new Color(0.11f, 0.28f, 0.17f, 0.96f);

        TMP_Text fbTitle = CreateTMP("FeedbackTitle", fbBox.transform, "Info Edukasi", 22, FontStyles.Bold, TextAlignmentOptions.Left, new Color(0.65f, 1f, 0.72f));
        SetTopAnchored(fbTitle.rectTransform, 20f, -10f, 1132f, 30f);

        TMP_Text fbBody = CreateTMP("FeedbackBody", fbBox.transform, "...", 23, FontStyles.Normal, TextAlignmentOptions.TopLeft, Color.white);
        SetTopAnchored(fbBody.rectTransform, 20f, -42f, 1132f, 82f);

        // Next Button
        Button nextBtn = CreateStyledButton("QuizNextButton", card.transform, "Soal Berikutnya", buttonSprite, AccentAmber, 26, out TMP_Text nextText);
        RectTransform nRt = nextBtn.GetComponent<RectTransform>();
        nRt.anchorMin = new Vector2(0.5f, 0f);
        nRt.anchorMax = new Vector2(0.5f, 0f);
        nRt.pivot = new Vector2(0.5f, 0f);
        nRt.anchoredPosition = new Vector2(0f, 28f);
        nRt.sizeDelta = new Vector2(400f, 68f);

        refs.QuizModal = overlay;
        refs.QuizHeaderText = header;
        refs.QuizScoreText = score;
        refs.QuizQuestionText = question;
        refs.QuizFeedbackBox = fbBox;
        refs.QuizFeedbackBg = fbBg;
        refs.QuizFeedbackTitle = fbTitle;
        refs.QuizFeedbackBody = fbBody;
        refs.QuizNextButton = nextBtn;
        refs.QuizNextButtonText = nextText;
    }

    private static void BuildSummaryModal(Transform canvasTransform, Sprite buttonSprite, UIRefs refs)
    {
        GameObject overlay = CreateOverlay("SummaryModal", canvasTransform);

        GameObject card = CreateUIObject("Card", overlay.transform);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(980f, 620f);
        cardRt.anchoredPosition = Vector2.zero;

        card.AddComponent<Image>().color = PanelDark;
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = AccentAmber;
        outline.effectDistance = new Vector2(3f, -3f);

        TMP_Text title = CreateTMP("Title", card.transform, "HASIL INSPEKSI & KUIS HUTAN", 36, FontStyles.Bold, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.55f));
        SetTopAnchored(title.rectTransform, 40f, -40f, 900f, 50f);

        TMP_Text badge = CreateTMP("Badge", card.transform, "Lencana: Penjaga Rimba", 30, FontStyles.Bold, TextAlignmentOptions.Center, new Color(0.55f, 0.95f, 0.65f));
        SetTopAnchored(badge.rectTransform, 40f, -110f, 900f, 46f);

        GameObject statsBox = CreateUIObject("StatsBox", card.transform);
        SetTopAnchored(statsBox.GetComponent<RectTransform>(), 70f, -180f, 840f, 180f);
        statsBox.AddComponent<Image>().color = PanelSection;

        TMP_Text stats = CreateTMP("Stats", statsBox.transform, "...", 28, FontStyles.Normal, TextAlignmentOptions.Center, Color.white);
        StretchFull(stats.rectTransform, 24f, 18f);

        TMP_Text message = CreateTMP("Message", card.transform, "...", 25, FontStyles.Italic, TextAlignmentOptions.Center, new Color(0.88f, 0.92f, 0.88f));
        SetTopAnchored(message.rectTransform, 60f, -384f, 860f, 92f);

        Button exploreBtn = CreateStyledButton("ExploreMoreButton", card.transform, "Kembali Inspeksi", buttonSprite, AccentMuted, 24, out _);
        RectTransform eRt = exploreBtn.GetComponent<RectTransform>();
        eRt.anchorMin = new Vector2(0.5f, 0f);
        eRt.anchorMax = new Vector2(0.5f, 0f);
        eRt.pivot = new Vector2(0.5f, 0f);
        eRt.anchoredPosition = new Vector2(-215f, 38f);
        eRt.sizeDelta = new Vector2(360f, 68f);

        Button continueBtn = CreateStyledButton("ContinueSceneButton", card.transform, "Lanjut Laporan Rapat", buttonSprite, AccentGreen, 24, out _);
        RectTransform cRt = continueBtn.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0f);
        cRt.anchorMax = new Vector2(0.5f, 0f);
        cRt.pivot = new Vector2(0.5f, 0f);
        cRt.anchoredPosition = new Vector2(215f, 38f);
        cRt.sizeDelta = new Vector2(380f, 68f);

        refs.SummaryModal = overlay;
        refs.SummaryBadgeText = badge;
        refs.SummaryStatsText = stats;
        refs.SummaryMessageText = message;
        refs.SummaryExploreButton = exploreBtn;
        refs.SummaryContinueButton = continueBtn;
    }

    private static GameObject CreateOverlay(string name, Transform parent)
    {
        GameObject overlay = CreateUIObject(name, parent);
        StretchFull(overlay.GetComponent<RectTransform>());
        Image dim = overlay.AddComponent<Image>();
        dim.color = OverlayDim;
        dim.raycastTarget = true;
        return overlay;
    }

    private static Button CreateStyledButton(
        string name,
        Transform parent,
        string label,
        Sprite sprite,
        Color tint,
        float fontSize,
        out TMP_Text labelText)
    {
        GameObject go = CreateUIObject(name, parent);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = sprite != null ? Image.Type.Simple : Image.Type.Simple;
        img.color = tint;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        labelText = CreateTMP("Label", go.transform, label, fontSize, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(labelText.rectTransform, 14f, 6f);
        labelText.raycastTarget = false;
        return btn;
    }

    private static TMP_Text CreateTMP(
        string name,
        Transform parent,
        string text,
        float fontSize,
        FontStyles style,
        TextAlignmentOptions align,
        Color color)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.color = color;
        tmp.enableWordWrapping = true;
        return tmp;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5; // UI
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void StretchFull(RectTransform rt, float padX = 0f, float padY = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
    }

    private static void SetTopAnchored(RectTransform rt, float x, float y, float width, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(width, height);
    }

    private static Sprite CreateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        float rSq = r * r;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - r;
                float dy = y + 0.5f - r;
                float distSq = dx * dx + dy * dy;
                float alpha = distSq <= rSq ? 1f : 0f;
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
