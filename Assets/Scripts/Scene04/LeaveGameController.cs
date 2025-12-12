using UnityEngine;
using UnityEngine.SceneManagement; // OBLIGATORIU pentru schimbarea scenelor

public class LeaveGameController : MonoBehaviour
{
    // --- ADAUGA ASTA PENTRU A REPARA BUTOANELE ---
    void Start()
    {
        // Fortam mouse-ul sa fie vizibil
        Cursor.visible = true;
        // Fortam mouse-ul sa fie liber (sa se poata misca pe ecran)
        Cursor.lockState = CursorLockMode.None;
    }
    // Functia pentru Butonul "DA" (Chiar vreau sa plec)
    public void Yes_QuitGame()
    {
        Debug.Log("Jocul s-a inchis!");
        Application.Quit();
    }

    // Functia pentru Butonul "NU" (M-am razgandit, ma intorc)
    public void No_ReturnToGame()
    {
        SceneManager.LoadScene("MainEntrance");
    }
}