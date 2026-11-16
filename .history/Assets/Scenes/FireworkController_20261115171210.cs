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
    private ParticleSystem smugaPS; 
    private bool wybuchOdpalony = false;

    void Awake()
    {
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        
        smugaPS.Stop();
        wybuchPS.Stop();
    }

    void Update()
    {
        if (!jestWyrzutnia && czyLeci)
        {
            transform.Translate(Vector3.up * aktualnaPredkosc * Time.deltaTime, Space.World);

            if (aktualnaPredkosc > 0)
            {
                aktualnaPredkosc -= hamowanie * Time.deltaTime;
            }
            else
            {
                aktualnaPredkosc = 0; 
                czyLeci = false; 
                
                if (!wybuchOdpalony)
                {
                    // OSTATECZNY WYŁĄCZNIK: Całkowicie gasi i ukrywa smugę!
                    smugaPS.gameObject.SetActive(false); 
                    wybuchPS.Play();
                    wybuchOdpalony = true;
                }
            }
        }
    }

    public void UstawKolorIOdpal(string kolor)
    {
        if (!jestWyrzutnia) return; 

        GameObject nowaRakieta = Instantiate(gameObject, transform.position, transform.rotation);
        FireworkController skryptKlonu = nowaRakieta.GetComponent<FireworkController>();
        skryptKlonu.jestWyrzutnia = false;
        skryptKlonu.Wystrzel(kolor);
    }

    public void Wystrzel(string kolor)
    {
        smugaPS.gameObject.SetActive(true); // Upewnia się, że smuga jest widoczna przy starcie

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

        smugaPS.Clear();
        smugaPS.Play();
        
        Destroy(gameObject, 8f); 
    }
}