using System.Collections;
using TMPro;
using UnityEngine;

public class Scene02Events : MonoBehaviour
{
    [Header("Referinte UI si Obiecte")]
    [SerializeField] GameObject fadeScreenIn2;
    [SerializeField] GameObject char01;
    public GameObject char02;
    public GameObject textBox;
    public GameObject choiceButtons; // Panoul cu butoanele "Urcă" si "Explorează"

    [Header("Conectare cu Navigatia")]
    public NavigationController2 navController;

    [Header("Setari Text")]
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject nextBTN;
    [SerializeField] int eventPos = 0;

    void Start()
    {
        StartCoroutine(EventStarter());
    }

    void Update()
    {
        if (TextCreator.runTextPrint)
            textLength = TextCreator.charCount;
    }

    // --- EVENIMENTUL 0: INTRODUCEREA ---
    IEnumerator EventStarter()
    {
        yield return new WaitForSeconds(1f);
        if (fadeScreenIn2 != null) fadeScreenIn2.SetActive(false);
        if (char01 != null) char01.SetActive(true);
        yield return new WaitForSeconds(1);

        mainTextObject.SetActive(true);
        textToSpeak = "Bine ai venit în Corpul G! La parter, atmosfera e mereu plină de energie: studenții își iau o cafea, schimbă câteva vorbe și se pregătesc pentru următoarele seminare sau laboratoare.";

        if (textBox != null) textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;

        // Pornim scrierea textului
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;

        // --- MODIFICAREA IMPORTANTA ---
        // Am scos WaitUntil pentru ca bloca jocul. 
        // Acum asteptam 5 secunde (timp suficient sa se scrie textul) si apoi apare butonul SIGUR.
        yield return new WaitForSeconds(5f);

        if (nextBTN != null) nextBTN.SetActive(true); // <--- Aici apare butonul
        eventPos = 1;
    }

    // --- EVENIMENTUL 1: ALEGEREA (Se activeaza de la butonul Next) ---
    IEnumerator EventOne()
    {
        nextBTN.SetActive(false);

        textToSpeak = "Vrei să urcăm direct la etaj pentru a vedea laboratoarele, sau preferi să explorăm puțin parterul înainte?";
        textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;

        TextCreator.runTextPrint = true;

        // Asteptam 4 secunde sa citeasca
        yield return new WaitForSeconds(4f);

        // Activam panoul cu butoanele de alegere (Meniu_Start)
        if (choiceButtons != null)
        {
            choiceButtons.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    // --- BUTOANE ---
    public void NextButton()
    {
        if (eventPos == 1)
        {
            StartCoroutine(EventOne());
        }
    }

    public void Btn_UrcaScarile()
    {
        // Ascundem tot UI-ul curent
        textBox.SetActive(false);
        char01.SetActive(false);
        choiceButtons.SetActive(false);

        // Chemam functia din NavigationController2
        if (navController != null) navController.Play_UrcaScari();
    }

    public void Btn_ExploreazaParter()
    {
        textBox.SetActive(false);
        char01.SetActive(false);
        choiceButtons.SetActive(false);

        if (navController != null) navController.Play_ExploreazaParter();
    }
}