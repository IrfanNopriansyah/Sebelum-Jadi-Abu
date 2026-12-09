using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene05 : MonoBehaviour
{
    public GameObject mainTextObject;
    public GameObject fadeIn;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject nextButton;
    [SerializeField] GameObject optionAButton;
    [SerializeField] GameObject optionBButton;
    [SerializeField] GameObject optionCButton;
    [SerializeField] int eventPos = 0;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject raka;
    [SerializeField] GameObject wahyu;
    private bool hasChosen;

    void Update()
    {
        textLength = TextCreator.charCount;
    }
    void Start(){
        ResolveCharacterObjects();
        textBox.SetActive(false);
        nextButton.SetActive(false);
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        optionCButton.SetActive(false);
        ShowSpeaker("");
        StartCoroutine(EventStarter());
    }

    private void ResolveCharacterObjects()
    {
        if (textBox == null) return;
        if (raka == null)
        {
            Transform t = textBox.transform.Find("Raka");
            if (t != null) raka = t.gameObject;
        }
        if (wahyu == null)
        {
            Transform t = textBox.transform.Find("Pak_Wahyu");
            if (t != null) wahyu = t.gameObject;
        }
    }

    private void ShowSpeaker(string speaker, CharacterExpression expression = CharacterExpression.Normal)
    {
        bool showRaka = speaker == "Raka";
        bool showWahyu = speaker == "Pak Wahyu";

        if (raka != null)
        {
            raka.SetActive(showRaka);
            if (showRaka)
            {
                CharacterTalkAnimator.SetExpression(raka, expression);
            }
        }

        if (wahyu != null)
        {
            wahyu.SetActive(showWahyu);
            if (showWahyu)
            {
                CharacterTalkAnimator.SetExpression(wahyu, expression);
            }
        }
    }

    IEnumerator EventStarter(){
        fadeIn.SetActive(true);
        yield return new WaitForSeconds(2);
        fadeIn.SetActive(false);
        ShowSpeaker("Narator");
        textBox.SetActive(true);
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Keesokan harinya, Raka ditugaskan memimpin langsung tim ekspansi menuju titik lokasi di dalam hutan.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength >= currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 1;  
    }
    IEnumerator EventOne()
    {
        BgmManager.PlayTrack("BGM_Scene4", 1.2f);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Narator");
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Di tengah rimbunnya pepohonan hutan, dua rekan kerja Raka menurunkan beberapa jerigen plastik berisi bensin/solar dari mobil pikap dan mulai membukanya di dekat tumpukan semak kering.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 2;  
    }

    IEnumerator EventTwo()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Shocked);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Berhenti! Kalian bawa jerigen apa ini? Untuk apa bensin sebanyak ini di tengah hutan?";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 3; 
    }

    IEnumerator EventThree()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Rekan Kerja");
        charName.GetComponent<TMPro.TMP_Text>().text = "Rekan Kerja";
        textToSpeak = "Ini perintah langsung dari manajemen pusat, Ka. Lahan ini harus cepat dibersihkan pakai api biar target tanam bulan depan terkejar.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 4;  
    }

    IEnumerator EventFour()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Angry);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Kalian gila?! Api di hutan kering seperti ini bisa merembet puluhan kilometer dan membakar habis semuanya! Hentikan sekarang juga!";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 5;  
    }

    IEnumerator EventFive()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Narator");
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Tiba-tiba, ponsel Raka berdering";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 6;  
    }

    IEnumerator EventSix()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Pak Wahyu", CharacterExpression.Serious);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Raka, saya dengar dari mandor lapangan kamu menahan pekerjaan tim di sana. Jangan bertindak bodoh. Ikuti instruksi perusahaan dan jangan menghambat proyek ekspansi ini!";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 7;  
    }

    IEnumerator EventSeven()
    {
        nextButton.SetActive(false);
        textBox.SetActive(false);
        ShowSpeaker("");
        yield return new WaitForSeconds(1);
        optionAButton.SetActive(true);
        optionBButton.SetActive(true); 
        optionCButton.SetActive(true);
    }

    IEnumerator EventEight()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        optionCButton.SetActive(false);  
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Angry);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Saya tidak bisa melakukannya, Pak! Membakar hutan melanggar hukum dan akan menghancurkan lingkungan serta warga sekitar!";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 12;  
    }
    IEnumerator EventNine()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false); 
        optionCButton.SetActive(false); 
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Sad);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Baik, Pak... Saya mengerti. Saya akan perintahkan tim untuk segera melaksanakannya.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 12;  
    }
    IEnumerator EventTen()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        optionCButton.SetActive(false);  
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Doubt);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Pak, tolong beri kami waktu beberapa hari untuk membuka lahan dengan alat potong manual saja. Jangan pakai api, risikonya terlalu besar!";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 11;  
    }

IEnumerator EventEleven()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Pak Wahyu", CharacterExpression.Serious);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Tidak ada waktu untuk negosiasi, Raka! Kerjakan sekarang atau posisi kamu digantikan orang lain!";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 12;  
    }
    IEnumerator EventTwelve()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Narator");
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Raka menutup telepon dengan napas memburu.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = -1;  
    }

    public void NextButton()
    {
        if (eventPos == 1)
        {
            StartCoroutine(EventOne());
        }
        else if (eventPos == 2)
        {
            StartCoroutine(EventTwo());
        }
        else if (eventPos == 3)
        {
            StartCoroutine(EventThree());
        }
        else if (eventPos == 4)
        {
            StartCoroutine(EventFour());
        }
        else if (eventPos == 5)
        {
            StartCoroutine(EventFive());
        }
        else if (eventPos == 6)
        {
            StartCoroutine(EventSix());
        }
        else if (eventPos == 7)
        {
            StartCoroutine(EventSeven());
        }
        else if (eventPos == 11)
        {
            StartCoroutine(EventEleven());
        }
        else if (eventPos == 12)
        {
            StartCoroutine(EventTwelve());
        }
        else if (eventPos == -1)
        {
            string nextScene = GameProgressManager.Instance.ShouldEnterReportingBranch()
                ? "Scene06"
                : "Scene07";
            Debug.Log($"[Branching] KarmaScore={GameProgressManager.Instance.KarmaScore}, HasPhotoEvidence={GameProgressManager.Instance.HasPhotoEvidence} -> {nextScene}");
            SceneTransitionManager.LoadScene(nextScene);
        }
    }

    private void ChooseOption(int karmaDelta, int nextEventPos, IEnumerator routine)
    {
        if (hasChosen) return;
        hasChosen = true;
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        optionCButton.SetActive(false);
        GameProgressManager.Instance.AddKarma(karmaDelta);
        eventPos = nextEventPos;
        StartCoroutine(routine);
        textBox.SetActive(true);
    }

    public void OptionAButton()
    {
        ChooseOption(2, 8, EventEight());
    }

    public void OptionBButton()
    {
        ChooseOption(-2, 9, EventNine());
    }
    public void OptionCButton()
    {
        ChooseOption(0, 10, EventTen());
    }
}
