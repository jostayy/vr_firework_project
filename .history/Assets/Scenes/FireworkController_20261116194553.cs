using UnityEngine;

public class FireworkController : MonoBehaviour
{
    [Header("Czy to oryginał na ziemi?")]
    public bool jestWyrzutnia = true;

    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f;
    public float hamowanie = 7f;
    
    [Header("Światło Wybuchu")]
    public float silaSwiatla = 15f;      // Jak mocno ma oświetlić teren
    public float predkoscGasniecia = 8f; // Jak szybko światło znika po wybuchu
    
    private float aktualnaPredkosc = 0f;
    private bool czyLeci = false;
    
    private ParticleSystem wybuchPS;
    private ParticleSystem smugaPS; 
    private Light swiatloWybuchu; // Zmienna sterująca rozbłyskiem
    private bool wybuchOdpalony = false;

    void Awake()
    {
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        
        // Pobiera światło i upewnia się, że jest zgaszone przed startem
        swiatloWybuchu = GetComponent<Light>();
        if (swiatloWybuchu != null) swiatloWybuchu.intensity = 0f;
        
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
                    smugaPS.gameObject.SetActive(false); 
                    wybuchPS.Play();
                    
                    // Włącza pełną moc światła w klatce wybuchu
                    if (swiatloWybuchu != null) swiatloWybuchu.intensity = silaSwiatla;
                    
                    wybuchOdpalony = true;
                }
            }
        }

        // Płynne gaszenie światła (Ease Out) po wybuchu
        if (wybuchOdpalony && swiatloWybuchu != null && swiatloWybuchu.intensity > 0)
        {
            swiatloWybuchu.intensity -= predkoscGasniecia * Time.deltaTime;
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
        smugaPS.gameObject.SetActive(true); 

        ParticleSystem.MainModule wybuchMain = wybuchPS.main;
        ParticleSystem.MainModule smugaMain = smugaPS.main;

        // Ustawiamy kolor iskier ORAZ kolor naszego rozbłysku światła
        if (kolor == "red")
        {
            wybuchMain.startColor = Color.red;
            smugaMain.startColor = Color.red;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.red;
        }
        else if (kolor == "orange")
        {
            Color pomaranczowy = new Color(1f, 0.5f, 0f);
            wybuchMain.startColor = pomaranczowy;
            smugaMain.startColor = pomaranczowy;
            if (swiatloWybuchu != null) swiatloWybuchu.color = pomaranczowy;
        }
        else if (kolor == "green")
        {
            wybuchMain.startColor = Color.green;
            smugaMain.startColor = Color.green;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.green;
        }
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            smugaMain.startColor = Color.blue;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.blue;
        }

        aktualnaPredkosc = predkoscPoczatkowa;
        czyLeci = true;
        wybuchOdpalony = false;

        smugaPS.Clear();
        smugaPS.Play();
        
        Destroy(gameObject, 8f); 
    }
}