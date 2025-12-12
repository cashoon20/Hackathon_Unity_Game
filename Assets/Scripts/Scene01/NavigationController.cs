using UnityEngine;
using UnityEngine.SceneManagement; // Necesar pentru a schimba scenele

public class NavigationController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject panouMesaj; // Aici vom trage Panel-ul cu "Oops"

    // --- FUNCȚII PENTRU BUTOANE ---

    // 1. Stânga - Mergem la o altă scenă 
    public void MergiStanga()
    {
        // Asigură-te că scena "CladireStanga" este adăugată in Build Settings!
        SceneManager.LoadScene("CladireaG");
    }

    // 2. Dreapta - Mergem la o altă scenă
    public void MergiDreapta()
    {
        SceneManager.LoadScene("CladireaY");
    }

    // 3. Față - Afișăm mesajul de eroare (Demo)
    public void MergiFata()
    {
        // Activăm panoul cu mesajul
        panouMesaj.SetActive(true);
    }

    // 4. Spate - Mergem înapoi
    public void MergiSpate()
    {
        SceneManager.LoadScene("LeaveGame");
    }

    // --- FUNCȚIE PENTRU A ÎNCHIDE MESAJUL ---
    public void InchideMesaj()
    {
        panouMesaj.SetActive(false);
    }
}