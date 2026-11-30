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
<<<<<<< Updated upstream
=======
    [SerializeField] GameObject raka;
    [SerializeField] GameObject wahyu;
    [SerializeField] ForestInspectionManager inspectionManager;
>>>>>>> Stashed changes

    void Update()
    {
        textLength = TextCreator.charCount;
    }
    void Start(){
<<<<<<< Updated upstream
        textBox.SetActive(false);
        nextButton.SetActive(false);
=======
        if (textBox != null) textBox.SetActive(false);
        if (nextButton != null) nextButton.SetActive(false);
        if (raka != null) raka.SetActive(false);
        if (wahyu != null) wahyu.SetActive(false);
>>>>>>> Stashed changes
        StartCoroutine(EventStarter());
    }

    IEnumerator EventStarter(){
        yield return new WaitForSeconds(2);
        fadeIn.SetActive(false);
        //char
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
<<<<<<< Updated upstream
=======
        if (raka != null) raka.SetActive(true);
>>>>>>> Stashed changes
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
            SceneManager.LoadScene("Scene03");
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
        SceneManager.LoadScene("Scene03");
    }
}