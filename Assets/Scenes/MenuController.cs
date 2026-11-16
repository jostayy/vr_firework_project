using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Zauważ dodany "string kolor" w nawiasie
    public void OdpalFajerwerki(string kolor)
    {
        // Zapisujemy wybrany kolor do pamięci gry pod hasłem "WybranyKolor"
        PlayerPrefs.SetString("WybranyKolor", kolor);
        SceneManager.LoadScene("Fireworks");
    }
}