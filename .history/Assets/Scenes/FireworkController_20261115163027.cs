using UnityEngine;

public class FireworkController : MonoBehaviour
{
    [Header("Czy to oryginał na ziemi?")]
    public bool jestWyrzutnia = true;

    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f;
    public float hamowanie = 7f;
    
    private float aktualnaPredkosc = 0f;
    private bool czyLeci = false;
    private ParticleSystem wybuchPS;
    private bool wybuchOdpalony = false;

    void Awake()
    {
        // Pobieramy systemy z dzieci na samym początku
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        ParticleSystem smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        
        // Upewniamy się, że nic nie strzela samoistnie na starcie
        smugaPS.Stop();
        wybuchPS.Stop();
    }

    void Update()
    {
        // Porusza się TYLKO sklonowana rakieta, wyrzutnia na ziemi stoi w miejscu
        if (!jestWyrzutnia && czyLeci)
        {
            transform.Translate(Vector3.up * aktualnaPredkosc * Time.deltaTime, Space.World);

            if (aktualnaPredkosc > 0)
            {
                aktualnaPredkosc -= hamowanie * Time.deltaTime;
            }
            else
            {
                // RAKIETA ZATRZYMAŁA SIĘ NA GÓRZE - odpalamy wybuch dokładnie w tym momencie!
                aktualnaPredkosc = 0; 
                czyLeci = false; 
                
                if (!wybuchOdpalony)
                {
                    wybuchPS.Play();
                    wybuchOdpalony = true;
                }
            }
        }
    }

    public void UstawKolorIOdpal(string kolor)
    {
        if (!jestWyrzutnia) return; 

        // 1. Wyrzutnia na ziemi tworzy swoją idealną kopię (klona)
        GameObject nowaRakieta = Instantiate(gameObject, transform.position, transform.rotation);
        
        // 2. Mówimy kopii, że jest już wylatującym pociskiem
        FireworkController skryptKlonu = nowaRakieta.GetComponent<FireworkController>();
        skryptKlonu.jestWyrzutnia = false;
        
        // 3. Odpalamy sklonowany pocisk
        skryptKlonu.Wystrzel(kolor);
    }

    public void Wystrzel(string kolor)
    {
        ParticleSystem smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        
        ParticleSystem.MainModule wybuchMain = wybuchPS.main;
        ParticleSystem.MainModule smugaMain = smugaPS.main;

        if (kolor == "red")
        {
            wybuchMain.startColor = Color.red;
            smugaMain.startColor = Color.red;
        }
        else if (kolor == "orange")
        {
            Color pomaranczowy = new Color(1f, 0.5f, 0f);
            wybuchMain.startColor = pomaranczowy;
            smugaMain.startColor = pomaranczowy;
        }
        else if (kolor == "green")
        {
            wybuchMain.startColor = Color.green;
            smugaMain.startColor = Color.green;
        }
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            smugaMain.startColor = Color.blue;
        }

        aktualnaPredkosc = predkoscPoczatkowa;
        czyLeci = true;
        wybuchOdpalony = false;

        // Odpalamy SAMĄ SMUGĘ (Wybuch odpali się z funkcji Update na górze)
        smugaPS.Clear();
        smugaPS.Play();
        
        // Niszczy klona po 8 sekundach, aby zniknął i nie zaciął pamięci telefonu
        Destroy(gameObject, 8f); 
    }
}