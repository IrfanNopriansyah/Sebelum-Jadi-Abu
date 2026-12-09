using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene03 : MonoBehaviour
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
        ShowSpeaker("Raka", CharacterExpression.Normal);
        textBox.SetActive(true);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Berdasarkan hasil inspeksi lapangan, kawasan sektor timur memiliki kerapatan pohon yang sangat tinggi dan berbatasan langsung dengan ekosistem alami, Pak.";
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
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Pak Wahyu", CharacterExpression.Serious);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Hmm... karena pohonnya lebat, biaya alat berat akan membengkak kalau kita pakai cara konvensional. Menurut kalian, bagaimana cara paling efektif membuka lahan ini?";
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
        textBox.SetActive(false);
        ShowSpeaker("");
        yield return new WaitForSeconds(1);
        optionAButton.SetActive(true);
        optionBButton.SetActive(true);
        optionCButton.SetActive(true);
    }

    IEnumerator EventThree()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        optionCButton.SetActive(false);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Normal);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Sebaiknya kita tetap mengikuti prosedur tebang pilih berizin dan analisis dampak lingkungan, Pak, meskipun butuh waktu lebih lama.";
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
        ShowSpeaker("Pak Wahyu", CharacterExpression.Serious);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Terlalu lambat dan mahal, Raka. Investor tidak mau menunggu terlalu lama.";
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

    IEnumerator EventFive()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false); 
        optionCButton.SetActive(false);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Doubt);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Kalau ingin menekan anggaran secara drastis dan cepat bersih, pembakaran terkendali bisa memangkas biaya operasional, Pak.";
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
        ShowSpeaker("Pak Wahyu", CharacterExpression.Smile);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Pemikiran yang praktis dan efisien. Kadang kita memang harus berani mengambil jalan pintas demi keuntungan.";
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

    IEnumerator EventSeven()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false); 
        optionCButton.SetActive(false);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Sad);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "(Menunduk diam sambil menatap catatan laporannya tanpa memberi usulan.)";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 8;  
    }

    IEnumerator EventEight()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false); 
        optionCButton.SetActive(false);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Pak Wahyu", CharacterExpression.Serious);
        charName.GetComponent<TMPro.TMP_Text>().text = "Pak Wahyu";
        textToSpeak = "Baik, kalau tidak ada masukan tegas, manajemen yang akan memikirkan keputusan paling efisien. Rapat selesai.";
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
        else if (eventPos == 4)
        {
            StartCoroutine(EventFour());
        }
        else if (eventPos == 6)
        {
            StartCoroutine(EventSix());
        }
        else if (eventPos == 8)
        {
            StartCoroutine(EventEight());
        }
        else if (eventPos == -1)
        {
            SceneTransitionManager.LoadScene("Scene04");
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
        ChooseOption(1, 3, EventThree());
    }

    public void OptionBButton()
    {
        ChooseOption(-2, 5, EventFive());
    }
    public void OptionCButton()
    {
        ChooseOption(0, 7, EventSeven());
    }
}
