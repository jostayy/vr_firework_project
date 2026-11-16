using UnityEngine;
using UnityEngine.InputSystem;

public class FireworkController : MonoBehaviour
{
    void Start()
    {
        // 1. Odczytujemy zapisany kolor (domyślnie czerwony)
        string kolor = PlayerPrefs.GetString("WybranyKolor", "red");
        
        // 2. Pobieramy ustawienia rakiety i wybuchu (wybuch to pierwszy obiekt-dziecko)
        ParticleSystem.MainModule rakietaMain = GetComponent<ParticleSystem>().main;
        ParticleSystem.MainModule wybuchMain = transform.GetChild(0).GetComponent<ParticleSystem>().main;

        // 3. Zmieniamy kolory w zależności od wyboru
        if (kolor == "red")
        {
            wybuchMain.startColor = Color.red;
            rakietaMain.startColor = Color.red;
        }
        else if (kolor == "orange")
        {
            Color pomaranczowy = new Color(1f, 0.5f, 0f);
            wybuchMain.startColor = pomaranczowy;
            rakietaMain.startColor = pomaranczowy;
        }
        else if (kolor == "green")
        {
            wybuchMain.startColor = Color.green;
            rakietaMain.startColor = Color.green;
        }
            // NIEBIESKI (dodajesz to)
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            rakietaMain.startColor = Color.blue;
        }
    }

    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            GetComponent<ParticleSystem>().Play();
        }
    }
}