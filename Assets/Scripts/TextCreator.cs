using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextCreator : MonoBehaviour
{
    public static TMPro.TMP_Text viewText;
    public static bool runTextPrint;
    public static bool isTyping { get; private set; }
    public static int charCount;
    [SerializeField] string transferText;
    [SerializeField] int internalCount;

    void OnDisable()
    {
        isTyping = false;
    }

    void Update()
    {
        internalCount = charCount;
        charCount = GetComponent<TMPro.TMP_Text>().text.Length;
        if (runTextPrint)
        {
            runTextPrint = false;
            viewText = GetComponent<TMPro.TMP_Text>();
            transferText = viewText.text;
            viewText.text = "";
            StopAllCoroutines();
            StartCoroutine(RollText());
        }
    }

    IEnumerator RollText()
    {
        isTyping = true;
        foreach (char c in transferText)
        {
            viewText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
        isTyping = false;
    }
}
