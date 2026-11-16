using UnityEngine;
using UnityEngine.InputSystem;

public class FireworkController : MonoBehaviour
{
    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f;
    public float hamowanie = 7f;
    
    private float aktualnaPredkosc = 0f;
    private bool czyLeci = false;
    private Vector3 startPos; // Zmienna zapamiętująca pozycję

    void Start()
    {
        // ZAPAMIĘTUJE oryginalne miejsce, w którym postawiłaś rakietę
        startPos = transform.position;
    }

    void Update()
    {
        if (czyLeci)
        {
            transform.Translate(Vector3.up * aktualnaPredkosc * Time.deltaTime);

            if (aktualnaPredkosc > 0)
            {
                aktualnaPredkosc -= hamowanie * Time.deltaTime;
            }
            else
            {
                aktualnaPredkosc = 0; 
                czyLeci = false; 
            }
        }
    }

    public void UstawKolorIOdpal(string kolor)
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule rakietaMain = ps.main;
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

        // NAPRAWA: Rakieta wraca dokładnie w to samo miejsce, gdzie była przed uruchomieniem gry
        transform.position = startPos; 
        
        aktualnaPredkosc = predkoscPoczatkowa;
        czyLeci = true;

        ps.Stop();
        ps.Clear();
        ps.Play();
    }
}