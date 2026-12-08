using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Menyimpan progres permainan secara persisten antar-scene:
/// skor Wawasan Rimba (kuis edukasi), Skor Karma tersembunyi, dan status bukti foto.
/// </summary>
public class GameProgressManager : MonoBehaviour
{
    private static GameProgressManager _instance;

    public static GameProgressManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("GameProgressManager");
                _instance = go.AddComponent<GameProgressManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    public int WawasanRimbaScore { get; private set; }
    public int TotalQuizzesAnswered { get; private set; }
    public int KarmaScore { get; private set; }
    public bool HasPhotoEvidence { get; private set; }

    private readonly HashSet<string> _answeredQuizIds = new HashSet<string>();
    private readonly HashSet<string> _correctQuizIds = new HashSet<string>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Mencatat hasil kuis berdasarkan quizId agar pengulangan scene tidak menggandakan skor.
    /// </summary>
    public void RecordQuizResult(string quizId, bool isCorrect, int points = 1)
    {
        if (string.IsNullOrEmpty(quizId))
        {
            return;
        }

        if (_answeredQuizIds.Add(quizId))
        {
            TotalQuizzesAnswered++;
        }

        if (isCorrect && _correctQuizIds.Add(quizId))
        {
            WawasanRimbaScore += points;
        }
    }

    public bool HasAnsweredQuiz(string quizId)
    {
        return !string.IsNullOrEmpty(quizId) && _answeredQuizIds.Contains(quizId);
    }

    public void AddKarma(int delta)
    {
        KarmaScore += delta;
        Debug.Log($"[Karma] Delta={delta:+0;-0;0}, Total={KarmaScore}");
    }

    public void SetPhotoEvidence(bool hasEvidence)
    {
        HasPhotoEvidence = hasEvidence;
        Debug.Log($"[Evidence] HasPhotoEvidence={HasPhotoEvidence}");
    }

    /// <summary>
    /// Mengembalikan true jika cerita masuk Cabang 1: Jalur Pelaporan & Hati Nurani
    /// (KarmaScore >= 1 atau pemain memfoto bukti). Jika false, masuk Cabang 2: Jalur Pembakaran & Kepatuhan.
    /// </summary>
    public bool ShouldEnterReportingBranch()
    {
        return KarmaScore >= 1 || HasPhotoEvidence;
    }

    public void ResetAllProgress()
    {
        WawasanRimbaScore = 0;
        TotalQuizzesAnswered = 0;
        KarmaScore = 0;
        HasPhotoEvidence = false;
        _answeredQuizIds.Clear();
        _correctQuizIds.Clear();
    }
}
