using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class NavigationController2 : MonoBehaviour
{
    [Header("Componente Video")]
    public VideoPlayer videoPlayer;
    public RawImage videoScreen;
    public GameObject mainInterface; // Pisica + Textul (dispar cand incepe orice video)

    [Header("Meniuri")]
    public GameObject meniuPrincipal; // (IMPORTANT) Aici tragi "Meniu_Start"
    public GameObject butonInapoi;    // Butonul "X" sau "Inapoi" care apare peste video

    [Header("--- SARI: Urca Scarile (Final) ---")]
    public VideoClip videoUrcaScari;
    public GameObject panelEtajChoices;   // Meniul care apare cand ajungi sus

    [Header("--- JOS: Exploreaza Parter (Preview) ---")]
    public VideoClip videoParter;
    // Aici nu mai avem nevoie de meniu special, pentru ca ne intoarcem la cel principal

    void Start()
    {
        if (videoPlayer != null) videoPlayer.loopPointReached += OnVideoFinished;

        // Ascundem elementele video la start
        if (videoScreen != null) videoScreen.gameObject.SetActive(false);
        if (butonInapoi != null) butonInapoi.gameObject.SetActive(false);
    }

    // --- FUNCTIA 1: URCA SCARILE (Ramane la fel - duce la etaj) ---
    public void Play_UrcaScari()
    {
        // Cand urcam, NU vrem buton de inapoi, ca mergem in alta zona
        StartCoroutine(PlayVideoSequence(videoUrcaScari, true));
    }

    // --- FUNCTIA 2: EXPLOREAZA PARTER (Acum e mod Tur Virtual) ---
    public void Play_ExploreazaParter()
    {
        // Cand exploram, VREM buton de inapoi
        StartCoroutine(PlayVideoSequence(videoParter, true));
    }

    // Functie noua pentru Butonul Exit -> Incarca alta scena
    public void LoadExitScene()
    {
        // ATENTIE: Inlocuieste "NumeleSceneiTale" cu numele EXACT al scenei
        // Daca scena ta se numeste "MeniuPrincipal", scrie "MeniuPrincipal"
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainEntrance");
    }

    // --- FUNCTIA NOUA: BUTONUL INAPOI ---
    public void Buton_InapoiLaMeniu()
    {
        // 1. Oprim videoul
        videoPlayer.Stop();

        // 2. Ascundem ecranul video si butonul de inapoi
        if (videoScreen != null) videoScreen.gameObject.SetActive(false);
        if (butonInapoi != null) butonInapoi.gameObject.SetActive(false);

        // 3. Re-afisam meniul principal ca sa alegi din nou
        if (meniuPrincipal != null) meniuPrincipal.SetActive(true);

        // 4. (Optional) Re-afisam pisica daca vr
        // if(mainInterface != null) mainInterface.SetActive(true);

        Cursor.visible = true;
    }

    // --- LOGICA INTERNA ---
    IEnumerator PlayVideoSequence(VideoClip clipDeRulat, bool afiseazaButonInapoi)
    {
        // Ascundem tot UI-ul curent
        if (mainInterface != null) mainInterface.SetActive(false);
        if (meniuPrincipal != null) meniuPrincipal.SetActive(false);
        if (panelEtajChoices != null) panelEtajChoices.SetActive(false);

        // Activam ecranul
        if (videoScreen != null) videoScreen.gameObject.SetActive(true);

        // Pornim video
        videoPlayer.clip = clipDeRulat;
        videoPlayer.Play();

        // Gestionam Butonul Inapoi
        if (afiseazaButonInapoi && butonInapoi != null)
        {
            butonInapoi.SetActive(true);
            Cursor.visible = true; // Mouse-ul trebuie sa fie vizibil ca sa apesi Back
        }
        else
        {
            if (butonInapoi != null) butonInapoi.SetActive(false);
            Cursor.visible = false; // Ascundem mouse-ul pentru imersiune (doar la urcat scari)
        }

        yield return null;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        // Daca suntem pe videoul cu scari, mergem la etaj
        if (vp.clip == videoUrcaScari)
        {
            vp.Pause();
            Cursor.visible = true;
            if (panelEtajChoices != null) panelEtajChoices.SetActive(true);
        }
        // Daca suntem pe videoul cu parterul
        else if (vp.clip == videoParter)
        {
            // Aici sunt doua optiuni:
            // Varianta A: Videoul se termina si te arunca automat inapoi in meniu
            // Buton_InapoiLaMeniu(); 

            // Varianta B (Aleasa acum): Videoul pune pauza si asteapta sa apesi tu "Inapoi"
            vp.Pause();
        }
    }

    // Functii extra (Exit, Lab)
    public void GoToLaborator() { UnityEngine.SceneManagement.SceneManager.LoadScene("ScenaLaborator"); }
    public void QuitGame() { Application.Quit(); }
}