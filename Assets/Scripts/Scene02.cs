using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene02 : MonoBehaviour
{
    public GameObject mainTextObject;
    public GameObject fadeIn;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject nextButton;
    [SerializeField] int eventPos = 0;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject raka;
    [SerializeField] GameObject wahyu;
    [SerializeField] ForestInspectionManager inspectionManager;

    void Update()
    {
        textLength = TextCreator.charCount;
    }
    void Start(){
        ResolveCharacterObjects();
        if (textBox != null) textBox.SetActive(false);
        if (nextButton != null) nextButton.SetActive(false);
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
        yield return new WaitForSeconds(2);
        fadeIn.SetActive(false);
        ShowSpeaker("Narator");
        yield return new WaitForSeconds(0.5f);
        textBox.SetActive(true);
        charName.GetComponent<TMPro.TMP_Text>().text = "Narator";
        textToSpeak = "Terlepas dari jawabannya, keesokan paginya Raka tetap dikirim untuk menginspeksi kawasan hutan tersebut. Di hadapannya terbentang ekosistem yang masih perawan, hijau, dan penuh kehidupan.";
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
        ShowSpeaker("Raka", CharacterExpression.Doubt);
        yield return new WaitForSeconds(0.5f);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Hutan ini masih sangat lebat dan segar. Udara di sini jauh berbeda dengan kota. Rasanya sayang sekali kalau semua pohon besar ini harus rata dengan tanah...";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength >= currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 2;  
    }

    IEnumerator EventTwo()
    {
        nextButton.SetActive(false);
        mainTextObject.SetActive(true);
        ShowSpeaker("Raka", CharacterExpression.Ready);
        charName.GetComponent<TMPro.TMP_Text>().text = "Raka";
        textToSpeak = "Baiklah, saatnya memulai inspeksi.";
        mainTextObject.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength >= currentTextLength);
        yield return new WaitForSeconds(0.05f);
        nextButton.SetActive(true);
        eventPos = 3;  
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
            StartForestInspectionMiniGame();
        }
        else if (eventPos == -1)
        {
            SceneTransitionManager.LoadScene("Scene03");
        }
    }

    private void StartForestInspectionMiniGame()
    {
        if (textBox != null) textBox.SetActive(false);
        if (nextButton != null) nextButton.SetActive(false);
        if (raka != null) raka.SetActive(false);

        if (inspectionManager == null)
        {
            inspectionManager = FindObjectOfType<ForestInspectionManager>();
        }

        if (inspectionManager == null)
        {
            inspectionManager = gameObject.AddComponent<ForestInspectionManager>();
        }

        inspectionManager.StartInspection(OnInspectionAndQuizCompleted);
    }

    private void OnInspectionAndQuizCompleted()
    {
        eventPos = -1;
        SceneTransitionManager.LoadScene("Scene03");
    }
}