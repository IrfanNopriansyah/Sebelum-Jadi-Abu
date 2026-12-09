using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene04 : MonoBehaviour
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
    [SerializeField] int eventPos = 0;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject raka;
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
    }

    private void ShowSpeaker(string speaker, CharacterExpression expression = CharacterExpression.Normal)
    {
        bool showRaka = speaker == "Raka";
        if (raka != null)
        {
            raka.SetActive(showRaka);
            if (showRaka)
            {
                CharacterTalkAnimator.SetExpression(raka, expression);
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
        textToSpeak = "Jam menunjukkan pukul 11 malam. Dikantor, terlihat Raka masih sibuk menyelesaikan laporan proyek ekspansi lahan perkebunan sawit di sektor timur. Ia terlihat lelah, namun tetap fokus pada pekerjaannya.";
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
        ShowSpeaker("Raka", CharacterExpression.Sad);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Akhirnya laporan selesai. Tinggal diletakkan di meja Pak Wahyu, lalu aku bisa pulang.";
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
        ShowSpeaker("Narator");
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Raka menuju ke ruangan Pak Wahyu. Disana Ia melihat sebuah berkas.";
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
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Shocked);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Ini... bukan pembukaan lahan biasa. Mereka sudah menyiapkan ratusan liter bahan bakar untuk membakar seluruh kawasan hutan besok pagi!";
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
        ShowSpeaker("Raka", CharacterExpression.Doubt);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Apa yang harus aku lakukan?";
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
        textBox.SetActive(false);
        ShowSpeaker("");
        yield return new WaitForSeconds(1);
        optionAButton.SetActive(true);
        optionBButton.SetActive(true);
    }

    IEnumerator EventSix()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Sad);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Sebaiknya jangan cari masalah, Raka. Itu urusan petinggi perusahaan. Kalau aku ikut campur, keluargaku yang jadi taruhannya.";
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

    IEnumerator EventSeven()
    {
        optionAButton.SetActive(false);
        optionBButton.SetActive(false); 
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Angry);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Ini kejahatan lingkungan. Kalau terjadi kebakaran besar, ribuan orang akan menderita. Aku harus simpan buktinya!";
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
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Narator");
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Raka lalu bergegas meninggalkan ruangan.";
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
        else if (eventPos == 8)
        {
            StartCoroutine(EventEight());
        }
        else if (eventPos == -1)
        {
            SceneTransitionManager.LoadScene("Scene05");
        }
    }

    private void ChooseOption(int karmaDelta, bool hasEvidence, int nextEventPos, IEnumerator routine)
    {
        if (hasChosen) return;
        hasChosen = true;
        optionAButton.SetActive(false);
        optionBButton.SetActive(false);
        GameProgressManager.Instance.AddKarma(karmaDelta);
        GameProgressManager.Instance.SetPhotoEvidence(hasEvidence);
        eventPos = nextEventPos;
        StartCoroutine(routine);
        textBox.SetActive(true);
    }

    public void OptionAButton()
    {
        ChooseOption(-2, false, 6, EventSix());
    }

    public void OptionBButton()
    {
        ChooseOption(2, true, 7, EventSeven());
    }
}
