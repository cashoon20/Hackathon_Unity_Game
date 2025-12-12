using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NavigationControllerY : MonoBehaviour
{
    [Header("Componente Video")]
    public VideoPlayer videoPlayer;
    public RawImage videoScreen;
    public GameObject mainInterface;

    [Header("Meniuri")]
    public GameObject meniuPrincipal; // (StartChoices)
    public GameObject butonInapoi;    // Butonul X

    [Header("--- TRASEU 1: Parter (Seminare) ---")]
    public VideoClip videoParter;
    public GameObject panelParterFinal; // Meniul care apare dupa video Parter

    [Header("--- TRASEU 2: Etaj 1 (Admin & Lab) ---")]
    public VideoClip videoEtaj1;
    public GameObject panelEtaj1Final;  // Meniul care apare dupa video Urcat

    void Start()
    {
        if (videoPlayer != null) videoPlayer.loopPointReached += OnVideoFinished;
        if (videoScreen != null) videoScreen.gameObject.SetActive(false);
        if (butonInapoi != null) butonInapoi.gameObject.SetActive(false);
    }

    // --- PLAY VIDEOS ---
    public void Play_Parter()
    {
        if (videoParter != null) StartCoroutine(PlayVideoSequence(videoParter));
    }

    public void Play_Etaj1()
    {
        if (videoEtaj1 != null) StartCoroutine(PlayVideoSequence(videoEtaj1));
    }

    // --- BUTONUL INAPOI ---
    public void Buton_InapoiLaMeniu()
    {
        if (videoPlayer != null) videoPlayer.Stop();

        if (videoScreen != null) videoScreen.gameObject.SetActive(false);
        if (butonInapoi != null) butonInapoi.gameObject.SetActive(false);

        HideAllPanels();

        if (meniuPrincipal != null) meniuPrincipal.SetActive(true);

        Cursor.visible = true;
    }

    // --- FUNCTII PENTRU SALI (PARTER) ---
    // Le pui pe butoanele din "panelParterFinal"
    public void LoadSeminarParter()
    {
        Debug.Log("Incarca Scena Seminar Parter");
        // SceneManager.LoadScene("ScenaSeminar"); 
    }

    // --- FUNCTII PENTRU SALI (ETAJ 1) ---
    // Le pui pe butoanele din "panelEtaj1Final"
    public void LoadSecretariat() { Debug.Log("Intra Secretariat"); }
    public void LoadConsiliu() { Debug.Log("Intra Sala Consiliu"); }
    public void LoadAdmitere() { Debug.Log("Intra Admitere"); }
    public void LoadSeminarEtaj() { Debug.Log("Intra Seminar Etaj"); }

    // Pentru laboratoarele de sus (doar text sau incarcare scena generica)
    public void LoadLaboratoareSus()
    {
        Debug.Log("Laboratoarele sunt la etajele superioare");
        // Aici poti incarca o scena de laborator sau afisa un mesaj
    }

    public void ExitGame() { Application.Quit(); }


    // --- LOGICA INTERNA ---
    IEnumerator PlayVideoSequence(VideoClip clipDeRulat)
    {
        if (mainInterface != null) mainInterface.SetActive(false);
        if (meniuPrincipal != null) meniuPrincipal.SetActive(false);
        HideAllPanels();

        if (videoScreen != null) videoScreen.gameObject.SetActive(true);

        if (videoPlayer != null)
        {
            videoPlayer.clip = clipDeRulat;
            videoPlayer.Play();
        }

        // Afisam butonul inapoi
        if (butonInapoi != null) butonInapoi.SetActive(true);

        Cursor.visible = false;
        yield return null;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        vp.Pause();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (vp.clip == videoParter)
        {
            if (panelParterFinal != null) panelParterFinal.SetActive(true);
        }
        else if (vp.clip == videoEtaj1)
        {
            if (panelEtaj1Final != null) panelEtaj1Final.SetActive(true);
        }
    }

    void HideAllPanels()
    {
        if (panelParterFinal != null) panelParterFinal.SetActive(false);
        if (panelEtaj1Final != null) panelEtaj1Final.SetActive(false);
    }
}