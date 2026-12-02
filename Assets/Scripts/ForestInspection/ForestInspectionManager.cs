using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mengelola alur Mini-Game Inspeksi Hutan & Kuis Wawasan Rimba pada Scene02.
/// </summary>
public class ForestInspectionManager : MonoBehaviour
{
    [Header("Scene References (Opsional - otomatis dicari jika kosong)")]
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private RectTransform backgroundTransform;
    [SerializeField] private Sprite buttonSprite;

    [Header("Aturan Inspeksi")]
    [SerializeField] private int minimumItemsToUnlockQuiz = 5;

    [Header("Data Inspeksi & Kuis (Dapat diedit langsung di Inspector)")]
    [SerializeField] private List<ForestInspectableItem> inspectableItems = new List<ForestInspectableItem>();
    [SerializeField] private List<ForestQuizQuestion> quizQuestions = new List<ForestQuizQuestion>();

    private ForestInspectionUIBuilder.UIRefs _ui;
    private Action _onCompleted;

    private readonly HashSet<string> _inspectedIds = new HashSet<string>();
    private ForestHotspotItem _activeHotspot;

    private int _currentQuestionIndex;
    private int _sessionCorrectCount;
    private bool _hasAnsweredCurrent;
    private bool _isBuilt;

    private static readonly Color OptionDefaultColor = new Color(0.15f, 0.24f, 0.19f, 0.96f);
    private static readonly Color OptionCorrectColor = new Color(0.16f, 0.56f, 0.30f, 1f);
    private static readonly Color OptionWrongColor = new Color(0.62f, 0.18f, 0.18f, 1f);
    private static readonly Color ButtonLockedColor = new Color(0.32f, 0.36f, 0.34f, 0.9f);
    private static readonly Color ButtonUnlockedColor = new Color(0.84f, 0.49f, 0.19f, 1f);

    private void Awake()
    {
        EnsureDefaultContent();
    }

    /// <summary>
    /// Memulai fase Inspeksi Hutan setelah dialog pembuka selesai.
    /// </summary>
    public void StartInspection(Action onCompleted)
    {
        _onCompleted = onCompleted;
        EnsureDefaultContent();

        if (!_isBuilt)
        {
            ResolveSceneReferences();
            _ui = ForestInspectionUIBuilder.BuildAll(
                targetCanvas.transform,
                backgroundTransform,
                inspectableItems,
                buttonSprite,
                OnHotspotClicked);

            WireButtons();
            _isBuilt = true;
        }

        _ui.HotspotRoot.SetActive(true);
        _ui.HudPanel.SetActive(true);
        _ui.InfoModal.SetActive(false);
        _ui.QuizModal.SetActive(false);
        _ui.SummaryModal.SetActive(false);

        UpdateHud();
        GameCursorManager.SetInspectionMode(true);
    }

    private void ResolveSceneReferences()
    {
        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }

        if (backgroundTransform == null && targetCanvas != null)
        {
            Transform bg = targetCanvas.transform.Find("Background");
            if (bg != null)
            {
                backgroundTransform = bg.GetComponent<RectTransform>();
            }
        }
    }

    private void WireButtons()
    {
        _ui.StartQuizButton.onClick.AddListener(StartQuiz);
        _ui.InfoCloseButton.onClick.AddListener(CloseInfoModal);
        _ui.QuizNextButton.onClick.AddListener(OnQuizNextClicked);
        _ui.SummaryExploreButton.onClick.AddListener(ReturnToInspectionFromSummary);
        _ui.SummaryContinueButton.onClick.AddListener(FinishMiniGame);

        for (int i = 0; i < _ui.QuizOptionButtons.Length; i++)
        {
            int index = i;
            _ui.QuizOptionButtons[i].onClick.AddListener(() => OnQuizOptionSelected(index));
        }
    }

    private void OnHotspotClicked(ForestHotspotItem hotspot)
    {
        if (hotspot == null || hotspot.Data == null)
        {
            return;
        }

        _activeHotspot = hotspot;
        ForestInspectableItem item = hotspot.Data;

        _ui.InfoCategoryText.text = item.category.ToUpperInvariant();
        _ui.InfoTitleText.text = item.displayName;
        _ui.InfoSubtitleText.text = item.subtitle;
        _ui.InfoDescriptionText.text = item.description;
        _ui.InfoRoleText.text = item.ecologicalRole;
        _ui.InfoImpactText.text = item.karhutlaImpact;

        _ui.InfoModal.SetActive(true);
        GameCursorManager.SetInspectionMode(false);
    }

    private void CloseInfoModal()
    {
        _ui.InfoModal.SetActive(false);

        if (_activeHotspot != null && _activeHotspot.Data != null)
        {
            _activeHotspot.MarkInspected();
            _inspectedIds.Add(_activeHotspot.Data.id);
            _activeHotspot = null;
            UpdateHud();
        }

        GameCursorManager.SetInspectionMode(true);
    }

    private void UpdateHud()
    {
        int total = inspectableItems.Count;
        int count = _inspectedIds.Count;
        int required = Mathf.Clamp(minimumItemsToUnlockQuiz, 1, total);
        bool unlocked = count >= required;

        if (unlocked)
        {
            _ui.HudProgressText.text = $"Diinspeksi: {count} / {total}  •  Kuis sudah terbuka!";
            _ui.StartQuizButton.interactable = true;
            _ui.StartQuizButton.GetComponent<Image>().color = ButtonUnlockedColor;
            _ui.StartQuizButtonText.text = "Mulai Kuis";
        }
        else
        {
            _ui.HudProgressText.text = $"Diinspeksi: {count} / {total} (Minimal {required} objek untuk membuka Kuis)";
            _ui.StartQuizButton.interactable = false;
            _ui.StartQuizButton.GetComponent<Image>().color = ButtonLockedColor;
            _ui.StartQuizButtonText.text = $"Mulai Kuis ({count}/{required})";
        }
    }

    private void StartQuiz()
    {
        _currentQuestionIndex = 0;
        _sessionCorrectCount = 0;

        _ui.HudPanel.SetActive(false);
        _ui.InfoModal.SetActive(false);
        _ui.SummaryModal.SetActive(false);
        _ui.QuizModal.SetActive(true);
        GameCursorManager.SetInspectionMode(false);

        ShowQuestion(_currentQuestionIndex);
    }

    private void ShowQuestion(int index)
    {
        _hasAnsweredCurrent = false;
        ForestQuizQuestion q = quizQuestions[index];

        _ui.QuizHeaderText.text = $"KUIS WAWASAN RIMBA  •  Soal {index + 1} / {quizQuestions.Count}";
        _ui.QuizScoreText.text = $"Benar: {_sessionCorrectCount}";
        _ui.QuizQuestionText.text = q.question;

        string[] prefixes = { "A. ", "B. ", "C. ", "D. " };
        for (int i = 0; i < 4; i++)
        {
            bool hasOption = q.options != null && i < q.options.Length && !string.IsNullOrEmpty(q.options[i]);
            _ui.QuizOptionButtons[i].gameObject.SetActive(hasOption);
            _ui.QuizOptionButtons[i].interactable = true;
            _ui.QuizOptionImages[i].color = OptionDefaultColor;

            if (hasOption)
            {
                _ui.QuizOptionTexts[i].text = prefixes[i] + q.options[i];
            }
        }

        _ui.QuizFeedbackBox.SetActive(false);
        _ui.QuizNextButton.gameObject.SetActive(false);
    }

    private void OnQuizOptionSelected(int selectedIndex)
    {
        if (_hasAnsweredCurrent)
        {
            return;
        }

        _hasAnsweredCurrent = true;
        ForestQuizQuestion q = quizQuestions[_currentQuestionIndex];
        bool isCorrect = selectedIndex == q.correctIndex;

        if (isCorrect)
        {
            _sessionCorrectCount++;
        }

        GameProgressManager.Instance.RecordQuizResult(q.quizId, isCorrect, 1);

        for (int i = 0; i < 4; i++)
        {
            _ui.QuizOptionButtons[i].interactable = false;

            if (i == q.correctIndex)
            {
                _ui.QuizOptionImages[i].color = OptionCorrectColor;
            }
            else if (i == selectedIndex && !isCorrect)
            {
                _ui.QuizOptionImages[i].color = OptionWrongColor;
            }
        }

        _ui.QuizScoreText.text = $"Benar: {_sessionCorrectCount}";
        _ui.QuizFeedbackBox.SetActive(true);

        if (isCorrect)
        {
            _ui.QuizFeedbackBg.color = new Color(0.11f, 0.30f, 0.18f, 0.96f);
            _ui.QuizFeedbackTitle.text = "JAWABAN TEPAT! (+1 Poin Wawasan Rimba)";
            _ui.QuizFeedbackTitle.color = new Color(0.65f, 1f, 0.72f);
        }
        else
        {
            _ui.QuizFeedbackBg.color = new Color(0.32f, 0.13f, 0.13f, 0.96f);
            _ui.QuizFeedbackTitle.text = "KURANG TEPAT — Info Edukasi:";
            _ui.QuizFeedbackTitle.color = new Color(1f, 0.72f, 0.65f);
        }

        _ui.QuizFeedbackBody.text = q.explanation;

        bool isLast = _currentQuestionIndex >= quizQuestions.Count - 1;
        _ui.QuizNextButtonText.text = isLast ? "Lihat Ringkasan" : "Soal Berikutnya";
        _ui.QuizNextButton.gameObject.SetActive(true);
    }

    private void OnQuizNextClicked()
    {
        _currentQuestionIndex++;
        if (_currentQuestionIndex < quizQuestions.Count)
        {
            ShowQuestion(_currentQuestionIndex);
        }
        else
        {
            ShowSummary();
        }
    }

    private void ShowSummary()
    {
        _ui.QuizModal.SetActive(false);
        _ui.SummaryModal.SetActive(true);

        int totalItems = inspectableItems.Count;
        int inspected = _inspectedIds.Count;
        int totalQ = quizQuestions.Count;
        int totalWawasan = GameProgressManager.Instance.WawasanRimbaScore;

        string badge;
        string msg;
        if (_sessionCorrectCount == totalQ)
        {
            badge = "Lencana: Penjaga Rimba Sejati";
            msg = "\"Hutan ini penuh kehidupan yang saling bergantung. Semua catatan ini harus kusampaikan di rapat nanti.\"";
        }
        else if (_sessionCorrectCount >= totalQ / 2)
        {
            badge = "Lencana: Pemerhati Hutan";
            msg = "\"Semakin mengenal ekosistem hutan ini, semakin berat rasanya jika semua ini harus hilang.\"";
        }
        else
        {
            badge = "Lencana: Penjelajah Pemula";
            msg = "\"Masih banyak hal penting tentang hutan yang perlu dipahami sebelum mengambil keputusan besar.\"";
        }

        _ui.SummaryBadgeText.text = badge;
        _ui.SummaryStatsText.text =
            $"Objek Hutan Diinspeksi : {inspected} / {totalItems}\n" +
            $"Jawaban Kuis Benar     : {_sessionCorrectCount} / {totalQ}\n" +
            $"Total Poin Wawasan Rimba : {totalWawasan}";
        _ui.SummaryMessageText.text = msg;

        // Tampilkan tombol Kembali Inspeksi jika masih ada objek yang belum dilihat
        _ui.SummaryExploreButton.gameObject.SetActive(inspected < totalItems);
    }

    private void ReturnToInspectionFromSummary()
    {
        _ui.SummaryModal.SetActive(false);
        _ui.HudPanel.SetActive(true);
        UpdateHud();
        GameCursorManager.SetInspectionMode(true);
    }

    private void FinishMiniGame()
    {
        GameCursorManager.SetInspectionMode(false);

        if (_ui != null)
        {
            _ui.HotspotRoot.SetActive(false);
            _ui.HudPanel.SetActive(false);
            _ui.InfoModal.SetActive(false);
            _ui.QuizModal.SetActive(false);
            _ui.SummaryModal.SetActive(false);
        }

        _onCompleted?.Invoke();
    }

    private void OnDisable()
    {
        GameCursorManager.SetInspectionMode(false);
    }

    private void EnsureDefaultContent()
    {
        if (inspectableItems == null || inspectableItems.Count == 0)
        {
            inspectableItems = CreateDefaultItems();
        }

        if (quizQuestions == null || quizQuestions.Count == 0)
        {
            quizQuestions = CreateDefaultQuestions();
        }
    }

    private static List<ForestInspectableItem> CreateDefaultItems()
    {
        return new List<ForestInspectableItem>
        {
            new ForestInspectableItem
            {
                id = "ular",
                displayName = "Ular Sanca Hutan",
                category = "Satwa",
                subtitle = "Predator Alami Kanopi & Lantai Hutan",
                description = "Ular hutan kerap melingkar di dahan pohon besar untuk beristirahat sekaligus mengawasi mangsa di bawahnya.",
                ecologicalRole = "Mengendalikan populasi tikus dan hewan pengerat secara alami agar keseimbangan rantai makanan hutan tetap terjaga.",
                karhutlaImpact = "Api yang merambat cepat membuat reptil sulit melarikan diri dan memaksa mereka masuk ke area permukiman warga.",
                normalizedRect = new Rect(0.02f, 0.69f, 0.25f, 0.19f)
            },
            new ForestInspectableItem
            {
                id = "tupai",
                displayName = "Tupai Pohon",
                category = "Satwa",
                subtitle = "Penghuni Lubang Pohon Tua",
                description = "Tupai memanfaatkan lubang pada batang pohon besar sebagai sarang aman dari pemangsa dan hujan.",
                ecologicalRole = "Membantu menyebarkan biji buah dan kacang-kacangan yang ikut menumbuhkan bibit pohon baru di hutan.",
                karhutlaImpact = "Hilangnya pohon tua berlubang membuat tupai kehilangan tempat berlindung dan sumber pakan utamanya.",
                normalizedRect = new Rect(0.06f, 0.50f, 0.08f, 0.15f)
            },
            new ForestInspectableItem
            {
                id = "jamur",
                displayName = "Jamur Hutan Pengurai",
                category = "Flora",
                subtitle = "Dekomposer Alami Lantai Hutan",
                description = "Jamur liar tumbuh subur di lantai hutan yang lembap, di sekitar akar pohon dan tumpukan daun gugur.",
                ecologicalRole = "Menguraikan kayu lapuk dan dedaunan mati menjadi humus serta nutrisi penting bagi kesuburan tanah hutan.",
                karhutlaImpact = "Suhu panas kebakaran mematikan mikroorganisme dan jamur tanah sehingga lahan menjadi tandus dan sulit pulih.",
                normalizedRect = new Rect(0.00f, 0.25f, 0.11f, 0.11f)
            },
            new ForestInspectableItem
            {
                id = "harimau",
                displayName = "Harimau Sumatera",
                category = "Satwa",
                subtitle = "Predator Puncak — Kritis Terancam Punah",
                description = "Harimau Sumatera adalah satwa endemik Indonesia yang membutuhkan wilayah hutan lebat yang luas untuk berburu.",
                ecologicalRole = "Sebagai predator puncak, keberadaannya menjaga keseimbangan populasi herbivora agar vegetasi hutan tidak rusak.",
                karhutlaImpact = "Pembakaran hutan memecah habitat harimau, mengurangi mangsa alami, dan memicu konflik berbahaya dengan manusia.",
                normalizedRect = new Rect(0.25f, 0.42f, 0.20f, 0.16f)
            },
            new ForestInspectableItem
            {
                id = "landak",
                displayName = "Landak Hutan",
                category = "Satwa",
                subtitle = "Mamalia Berduri Penghuni Semak",
                description = "Landak hidup di lantai hutan yang rimbun dan mengandalkan duri tajamnya sebagai pertahanan dari pemangsa.",
                ecologicalRole = "Aktivitas menggali tanah saat mencari akar dan umbi membantu menggemburkan tanah serta mempercepat penyerapan air.",
                karhutlaImpact = "Gerakan landak yang relatif lambat membuatnya sangat rentan terjebak kobaran api dan asap pekat saat Karhutla.",
                normalizedRect = new Rect(0.35f, 0.25f, 0.11f, 0.16f)
            },
            new ForestInspectableItem
            {
                id = "primata",
                displayName = "Primata Hutan Tropis (Gorila)",
                category = "Satwa",
                subtitle = "Kera Besar Pemencar Biji Hutan Tropis",
                description = "Primata besar hidup berkelompok di hutan hujan tropis yang lebat dan bergantung penuh pada tutupan vegetasi alami.",
                ecologicalRole = "Konsumsi buah dan dedaunan dalam jumlah besar membantu regenerasi hutan melalui penyebaran biji secara alami.",
                karhutlaImpact = "Kehilangan tutupan hutan menghancurkan sumber pakan harian dan menurunkan populasi primata secara drastis.",
                normalizedRect = new Rect(0.51f, 0.31f, 0.20f, 0.32f)
            },
            new ForestInspectableItem
            {
                id = "rangkong",
                displayName = "Burung Rangkong / Enggang",
                category = "Satwa",
                subtitle = "Petani Hutan — Satwa Kanopi",
                description = "Burung berparuh besar ini bertengger di tajuk pohon tinggi dan mampu terbang jauh melintasi kawasan hutan.",
                ecologicalRole = "Dijuluki 'petani hutan' karena menyebarkan biji buah-buahan hutan hingga berkilo-kilometer jauhnya.",
                karhutlaImpact = "Asap tebal mengganggu navigasi terbang dan rusaknya pohon tinggi menghilangkan lokasi bersarangnya.",
                normalizedRect = new Rect(0.66f, 0.64f, 0.10f, 0.14f)
            },
            new ForestInspectableItem
            {
                id = "orangutan",
                displayName = "Orangutan",
                category = "Satwa",
                subtitle = "Satwa Endemik Dilindungi — Sangat Terancam Punah",
                description = "Orangutan menghabiskan sebagian besar hidupnya di atas pepohonan hutan hujan Sumatra dan Kalimantan.",
                ecologicalRole = "Membantu membuka celah sinar matahari di kanopi dan menyebarkan ratusan jenis biji pohon hutan.",
                karhutlaImpact = "Kebakaran hutan menghanguskan sarang pohon orangutan dan menyebabkan ribuan individu mati atau terluka setiap dekade.",
                normalizedRect = new Rect(0.75f, 0.39f, 0.11f, 0.17f)
            },
            new ForestInspectableItem
            {
                id = "pohon_primer",
                displayName = "Pohon Besar Hutan Primer",
                category = "Flora",
                subtitle = "Penyangga Utama Paru-Paru Dunia",
                description = "Pohon raksasa berusia puluhan hingga ratusan tahun ini membentuk kanopi rapat yang menjaga suhu hutan tetap sejuk.",
                ecologicalRole = "Menyerap karbon dioksida dalam jumlah besar, menghasilkan oksigen, dan akarnya menahan erosi serta menyimpan air tanah.",
                karhutlaImpact = "Sekali terbakar habis, karbon yang tersimpan lepas ke atmosfer dan butuh puluhan hingga ratusan tahun untuk pulih.",
                normalizedRect = new Rect(0.86f, 0.28f, 0.12f, 0.54f)
            },
            new ForestInspectableItem
            {
                id = "ikan_sungai",
                displayName = "Ikan & Sungai Hutan",
                category = "Ekosistem Air",
                subtitle = "Sumber Air Bersih Warga & Satwa",
                description = "Sungai jernih yang mengalir di tengah hutan menjadi sumber minum satwa liar sekaligus warga kampung di hilir.",
                ecologicalRole = "Menjaga siklus air alami; hutan di sekitarnya menyaring air hujan agar sungai tetap jernih dan tidak meluap saat hujan.",
                karhutlaImpact = "Abu sisa pembakaran mencemari air sungai, menurunkan kadar oksigen air, dan mematikan ikan serta biota sungai.",
                normalizedRect = new Rect(0.52f, 0.08f, 0.23f, 0.17f)
            },
            new ForestInspectableItem
            {
                id = "katak",
                displayName = "Katak Pohon",
                category = "Satwa",
                subtitle = "Bioindikator Kesehatan Lingkungan",
                description = "Katak pohon hidup di area lembap dekat sungai dan dedaunan hutan dengan kulit tipis yang mudah menyerap air.",
                ecologicalRole = "Mengendalikan populasi serangga seperti nyamuk sekaligus menjadi penanda alami bahwa air dan udara masih bersih.",
                karhutlaImpact = "Karena kulitnya sangat sensitif terhadap racun, polusi asap dan abu kebakaran dapat langsung mematikan populasi katak.",
                normalizedRect = new Rect(0.84f, 0.10f, 0.10f, 0.12f)
            }
        };
    }

    private static List<ForestQuizQuestion> CreateDefaultQuestions()
    {
        return new List<ForestQuizQuestion>
        {
            new ForestQuizQuestion
            {
                quizId = "scene02_q1_pdf",
                question = "Hutan hujan tropis seperti yang diinspeksi Raka sering dijuluki sebagai \"paru-paru dunia\" karena peran ekologisnya yang sangat vital. Manakah di bawah ini yang merupakan fungsi utama ekosistem hutan primer bagi lingkungan sekitar?",
                options = new[]
                {
                    "Meningkatkan suhu permukaan tanah agar tanaman industri cepat tumbuh",
                    "Menyerap karbon dioksida, menyimpan cadangan air tanah, dan menjadi habitat keanekaragaman hayati",
                    "Mengurangi curah hujan lokal agar lahan tidak mudah berlumpur",
                    "Menghasilkan gas metana dalam jumlah besar untuk atmosfer"
                },
                correctIndex = 1,
                explanation = "Tepat! Hutan alami berfungsi sebagai penyerap emisi karbon utama, pengatur tata air pencegah banjir dan kekeringan, serta rumah bagi ribuan spesies flora dan fauna."
            },
            new ForestQuizQuestion
            {
                quizId = "scene02_q2_satwa",
                question = "Dari hasil inspeksi, hutan ini dihuni satwa dilindungi seperti Orangutan dan Harimau Sumatera. Apa dampak langsung jika hutan alami ini dibuka dengan cara dibakar?",
                options = new[]
                {
                    "Populasi satwa liar akan meningkat pesat karena lahan menjadi lebih terbuka",
                    "Satwa liar langsung beradaptasi hidup di perkebunan monokultur tanpa masalah",
                    "Satwa kehilangan habitat dan sumber makanan, terancam punah, serta rawan masuk ke permukiman warga",
                    "Tidak berdampak apa-apa karena satwa bisa pindah dalam hitungan menit"
                },
                correctIndex = 2,
                explanation = "Benar! Pembakaran hutan menghancurkan tempat tinggal dan sumber pakan satwa liar, mempercepat kepunahan, serta memicu konflik satwa dengan manusia."
            },
            new ForestQuizQuestion
            {
                quizId = "scene02_q3_flora",
                question = "Selain menghasilkan oksigen, apa peran penting pepohonan besar kanopi dan jamur pengurai yang kamu temukan di lantai hutan?",
                options = new[]
                {
                    "Akar pohon menahan erosi dan menyimpan air tanah, sedangkan jamur menguraikan serasah menjadi humus penyubur tanah",
                    "Pohon besar menyerap seluruh air sungai hingga kering dan jamur menghambat pertumbuhan bibit",
                    "Keduanya hanya berfungsi sebagai hiasan visual hutan tanpa peran ekologis",
                    "Jamur membuat tanah mudah terbakar secara alami setiap musim hujan"
                },
                correctIndex = 0,
                explanation = "Tepat! Pohon besar menjaga tata air serta struktur tanah, sementara jamur pengurai mendaur ulang daun dan kayu lapuk menjadi nutrisi alami."
            },
            new ForestQuizQuestion
            {
                quizId = "scene02_q4_bioindikator",
                question = "Di tepi sungai hutan yang jernih terlihat ikan dan katak pohon. Mengapa keberadaan katak di sekitar sungai hutan sering dijadikan indikator lingkungan yang sehat?",
                options = new[]
                {
                    "Karena katak hanya mau hidup di sungai yang tercemar limbah industri",
                    "Karena katak memakan pohon-pohon besar di tepi sungai",
                    "Karena katak kebal terhadap api dan asap tebal kebakaran hutan",
                    "Karena kulit katak sangat sensitif terhadap polusi air dan abu pembakaran, sehingga keberadaannya menandakan air dan udara masih bersih"
                },
                correctIndex = 3,
                explanation = "Benar sekali! Amfibi seperti katak bernapas dan menyerap air melalui kulit tipisnya, sehingga menjadi bioindikator penting kebersihan ekosistem hutan dan sungai."
            }
        };
    }
}
