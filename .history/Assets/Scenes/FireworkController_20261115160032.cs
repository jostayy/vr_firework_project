using UnityEngine;
using UnityEngine.InputSystem;

public class FireworkController : MonoBehaviour
{
    // --- NOWE ZMIENNE DO RUCHU ---
    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f; // Szybkość startowa po kliknięciu
    public float hamowanie = 7f;           // Jak szybko rakieta traci prędkość
    
    private float aktualnaPredkosc = 0f;
    private bool czyLeci = false;          // Flaga sprawdzająca, czy rakieta jest w powietrzu

    void Update()
    {
        // Ta część wykonuje się co klatkę gry
        if (czyLeci)
        {
            // Przesuwa obiekt rakiety prosto do góry
            transform.Translate(Vector3.up * aktualnaPredkosc * Time.deltaTime);

            // Stopniowo zmniejsza prędkość (efekt zwalniania)
            if (aktualnaPredkosc > 0)
            {
                aktualnaPredkosc -= hamowanie * Time.deltaTime;
            }
            else
            {
                // Rakieta całkowicie wyhamowała przed wybuchem
                aktualnaPredkosc = 0; 
                czyLeci = false; 
            }
        }
    }

    // Tę funkcję podepniemy bezpośrednio pod przyciski!
    public void UstawKolorIOdpal(string kolor)
    {
        ParticleSystem.MainModule rakietaMain = GetComponent<ParticleSystem>().main;
        ParticleSystem.MainModule wybuchMain = transform.GetChild(0).GetComponent<ParticleSystem>().main;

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
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            rakietaMain.startColor = Color.blue;
        }

        // --- NOWE LINIJKI: Przygotowanie do lotu ---
        // Cofa rakietę na ziemię przed każdym nowym strzale (zakładamy, że trawa jest na wysokości Y = 0)
        transform.position = new Vector3(transform.position.x, 0, transform.position.z); 
        
        // Nadaje pełną prędkość i pozwala jej lecieć w górę
        aktualnaPredkosc = predkoscPoczatkowa;
        czyLeci = true;

        // Zatrzymuje stary strzał, czyści niewidzialne resztki i odtwarza od nowa
        ParticleSystem ps = GetComponent<ParticleSystem>();
        ps.Stop();
        ps.Clear();
        ps.Play();
    }
}