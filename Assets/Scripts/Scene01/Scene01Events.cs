using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene01Events : MonoBehaviour
{
    public GameObject fadeScreenIn;
    public GameObject char01; 
    public GameObject char02;
    public GameObject textBox;

    public GameObject choiceButtons;


    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject nextBTN;
    [SerializeField] int eventPos = 0;
    //[SerializeField] GameObject charName;
    [SerializeField] GameObject fadeOut;

    void Update()
    {
        textLength = TextCreator.charCount;
    }
    void Start()
    {
        StartCoroutine(EventStarter());
    }

    IEnumerator EventStarter()
    {
        // event 0
        yield return new WaitForSeconds(2);
        fadeScreenIn.SetActive(false);
        char01.SetActive(true);
        yield return new WaitForSeconds(1);
        // Text will be here
        mainTextObject.SetActive(true);
        textToSpeak = "Hey! Eu sunt HT101, asistentul tău virtual. Hai să explorăm împreună campusul studențesc! Aceasta este versiunea demo… dar aventura abia începe.";

        textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.03f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.5f);
        nextBTN.SetActive(true);
        eventPos = 1;
        //textBox.SetActive(true);
        //yield return new WaitForSeconds(2);
        
        //char02.SetActive(true);
        //yield return new WaitForSeconds(0.5f);
        //char01.SetActive(false);

    }

    IEnumerator EventOne()
    {
        // Ascundem butonul de Next pentru ca acum urmeaza alegerea
        nextBTN.SetActive(false);

        // Schimbam personajele (optional, conform codului tau)
        char01.SetActive(false);
        char02.SetActive(true);

        textToSpeak = "Alege unde vrei să mergem mai departe.";

        textBox.GetComponent<TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;

        TextCreator.runTextPrint = true;

        yield return new WaitForSeconds(0.03f);
        yield return new WaitUntil(() => textLength == currentTextLength); // Asteapta sa se scrie tot textul

        yield return new WaitForSeconds(0.5f); // O mica pauza dramatica

        // --- AICI APAR BUTOANELE ---
        if (choiceButtons != null)
        {
            choiceButtons.SetActive(true);

            // OPTIONAL: Activam cursorul daca era ascuns
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

    }

    //IEnumerator EventTwo()
    //{
    //    // event 2
    //    nextBTN.SetActive(false);
    //    char02.SetActive(true);
    //    textBox.SetActive(true);
    //    fadeOut.SetActive(true);
    //    yield return new WaitForSeconds(2);

    //    eventPos = 2;

    //}

    public void NextButton()
    {
        if(eventPos == 1)
        {
            StartCoroutine(EventOne());
        }

        //if (eventPos == 2)
        //{
        //    StartCoroutine(EventTwo());
        //}
    }
}
