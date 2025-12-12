using System.Collections;
using TMPro;
using UnityEngine;

public class SceneEventsY : MonoBehaviour
{
    [Header("Referinte UI si Obiecte")]
    [SerializeField] GameObject fadeScreenIn;
    [SerializeField] GameObject char01;
    public GameObject textBox;
    public GameObject choiceButtons; // Meniul Principal de start

    [Header("Conectare cu Navigatia Y")]
    public NavigationControllerY navControllerY;

    [Header("Setari Text")]
    [SerializeField] string textToSpeak;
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
        {
            // Update logic
        }
    }

    // --- INTRODUCEREA ---
    IEnumerator EventStarter()
    {
        yield return new WaitForSeconds(1f);
        if (fadeScreenIn != null) fadeScreenIn.SetActive(false);
        if (char01 != null) char01.SetActive(true);
        yield return new WaitForSeconds(1);

        mainTextObject.SetActive(true);

        // --- TEXTUL ACTUALIZAT ---
        textToSpeak = "Bine ai venit în Corpul Y! La parter găsim săli de seminar, iar la Etajul 1 se află zona administrativă (Secretariat, Admitere) și alte săli de curs. Laboratoarele sunt la etajele superioare.";

        if (textBox != null) textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        TextCreator.runTextPrint = true;

        // Asteptam 6 secunde (textul e putin mai lung)
        yield return new WaitForSeconds(6f);

        if (nextBTN != null) nextBTN.SetActive(true);
        eventPos = 1;
    }

    // --- TEXTUL DE ALEGERI ---
    IEnumerator EventOne()
    {
        nextBTN.SetActive(false);

        textToSpeak = "Unde dorești să mergem? Putem explora zona de la parter sau putem urca la Etajul 1 la administrație și salile unde au loc seminarele.";
        textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        TextCreator.runTextPrint = true;

        yield return new WaitForSeconds(4f);

        // Activam butoanele principale
        if (choiceButtons != null)
        {
            choiceButtons.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void NextButton()
    {
        if (eventPos == 1) StartCoroutine(EventOne());
    }

    // --- BUTOANELE DE START ---

    // Butonul: "Explorează Parter"
    public void Btn_ExploreazaParter()
    {
        AscundeTotUI();
        if (navControllerY != null) navControllerY.Play_Parter();
    }

    // Butonul: "Urcă la Etajul 1"
    public void Btn_UrcaLaEtaj()
    {
        AscundeTotUI();
        if (navControllerY != null) navControllerY.Play_Etaj1();
    }

    void AscundeTotUI()
    {
        textBox.SetActive(false);
        char01.SetActive(false);
        choiceButtons.SetActive(false);
    }
}