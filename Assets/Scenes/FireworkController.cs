using UnityEngine;

public class FireworkController : MonoBehaviour
{
    [Header("Czy to oryginał na ziemi?")]
    public bool jestWyrzutnia = true;

    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f;
    public float hamowanie = 7f;

    [Header("Światło Wybuchu")]
    public float silaSwiatla = 2f;
    public float predkoscGasniecia = 8f;

    [Header("Efekty")]
    public bool weglowyEfekt = false;      // czy efekt złotej kurtyny (charcoal) jest włączony
    public GameObject wskaznikWegla;       // opcjonalnie: obiekt pokazujący, że węgiel jest włączony

    [Header("Dźwięki")]
    public AudioClip dzwiekLotu;
    public AudioClip dzwiekWybuchu;
    private AudioSource zrodloLotu;
    private AudioSource zrodloWybuchu;

    private float aktualnaPredkosc = 0f;
    private bool czyLeci = false;

    private ParticleSystem wybuchPS;
    private ParticleSystem smugaPS;
    private ParticleSystem glowPS;
    private ParticleSystem dymPS;
    private ParticleSystem kurtynaPS;      // złota kurtyna (efekt: węgiel drzewny)
    private bool kurtynaWlaczona = false;
    private Light swiatloWybuchu;
    private bool wybuchOdpalony = false;

    void Awake()
    {
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();

        Transform glowTransform = transform.Find("Explosion/SkyGlow");
        if (glowTransform != null) glowPS = glowTransform.GetComponent<ParticleSystem>();

        Transform dymTransform = transform.Find("Explosion/Dym");
        if (dymTransform != null) dymPS = dymTransform.GetComponent<ParticleSystem>();

        Transform kurtynaTransform = transform.Find("Explosion/ZlotaKurtyna");
        if (kurtynaTransform != null) kurtynaPS = kurtynaTransform.GetComponent<ParticleSystem>();

        swiatloWybuchu = GetComponent<Light>();
        if (swiatloWybuchu != null) swiatloWybuchu.intensity = 0f;

        // Skrypt automatycznie podłącza sobie dwa głośniki z obiektu Raquet
        AudioSource[] glosniki = GetComponents<AudioSource>();
        if (glosniki.Length >= 2)
        {
            zrodloLotu = glosniki[0];
            zrodloWybuchu = glosniki[1];
        }

        smugaPS.Stop();
        wybuchPS.Stop();
        if (glowPS != null) glowPS.Stop();
        if (dymPS != null) dymPS.Stop();
        if (kurtynaPS != null) kurtynaPS.Stop();

        // Wskaźnik węgla pokazuje aktualny stan przełącznika
        if (wskaznikWegla != null) wskaznikWegla.SetActive(weglowyEfekt);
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
                    wybuchPS.Play(false); 
                    if (glowPS != null) glowPS.Play();
                    if (dymPS != null) dymPS.Play();
                    if (kurtynaWlaczona && kurtynaPS != null) kurtynaPS.Play();
                    if (swiatloWybuchu != null) swiatloWybuchu.intensity = silaSwiatla;

                    // Wyłącza dźwięk lotu i odpala huk wybuchu z opóźnieniem zależnym od odległości
                    if (zrodloLotu != null) zrodloLotu.Stop();
                    if (zrodloWybuchu != null && dzwiekWybuchu != null)
                    {
                        Transform kam = Camera.main != null ? Camera.main.transform : null;
                        float dystans = kam != null ? Vector3.Distance(kam.position, transform.position) : 0f;
                        zrodloWybuchu.clip = dzwiekWybuchu;
                        zrodloWybuchu.PlayDelayed(dystans / 343f); // prędkość dźwięku 343 m/s
                    }

                    wybuchOdpalony = true;
                }
            }
        }

        if (wybuchOdpalony && swiatloWybuchu != null && swiatloWybuchu.intensity > 0)
        {
            swiatloWybuchu.intensity = Mathf.Max(0f, swiatloWybuchu.intensity - predkoscGasniecia * Time.deltaTime);
        }
    }

    // Podpinane pod przycisk "Charcoal" w UI: włącza lub wyłącza efekt złotej kurtyny
    public void PrzelaczWegiel()
    {
        weglowyEfekt = !weglowyEfekt;
        if (wskaznikWegla != null) wskaznikWegla.SetActive(weglowyEfekt);
    }

    // Przyciski kolorów wywołują tę metodę. Efekt zależy od przełącznika węgla.
    public void UstawKolorIOdpal(string kolor)
    {
        UstawKolorIOdpal(kolor, weglowyEfekt);
    }

    // zWeglem = true dodaje efekt złotej kurtyny (charcoal)
    public void UstawKolorIOdpal(string kolor, bool zWeglem)
    {
        if (!jestWyrzutnia) return;

        // Losowe przesunięcie na boki (X i Z), Y zostaje bez zmian (na ziemi)
        Vector3 losowaPozycja = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));

        // Losowe wychylenie rakiety (do 15 stopni w każdą stronę)
        Quaternion losowyKat = transform.rotation * Quaternion.Euler(Random.Range(-15f, 15f), 0, Random.Range(-15f, 15f));

        GameObject nowaRakieta = Instantiate(gameObject, losowaPozycja, losowyKat);
        FireworkController skryptKlonu = nowaRakieta.GetComponent<FireworkController>();
        skryptKlonu.jestWyrzutnia = false;
        skryptKlonu.kurtynaWlaczona = zWeglem;
        skryptKlonu.Wystrzel(kolor);
    }

    static Color KolorZNazwy(string k)
    {
        switch (k)
        {
            case "red":    return new Color(1f, 0.15f, 0.1f);
            case "orange": return new Color(1f, 0.5f, 0.1f);
            case "green":  return new Color(0.2f, 1f, 0.3f);
            case "blue":   return new Color(0.25f, 0.5f, 1f);
            default:       return Color.white;
        }
    }

    void UstawKolorGwiazd(ParticleSystem ps, Color c)
    {
        var main = ps.main;
        main.startColor = Color.white;   // kolor niesie gradient poniżej

        var col = ps.colorOverLifetime;
        col.enabled = true;

        var g = new Gradient();
        g.SetKeys(
            new[] {
                new GradientColorKey(Color.white, 0f),     // biały, "gorący" początek
                new GradientColorKey(c, 0.15f),
                new GradientColorKey(c, 0.7f),
                new GradientColorKey(c * 0.3f, 1f) },
            new[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.7f),
                new GradientAlphaKey(0f, 1f) });
        col.color = g;
    }

    public void Wystrzel(string kolor)
    {
        smugaPS.gameObject.SetActive(true);

        Color c = KolorZNazwy(kolor);

        // Ogon rakiety jest zawsze złoty. Kolor pojawia się dopiero przy wybuchu.
        var smugaMain = smugaPS.main;
        smugaMain.startColor = new Color(1f, 0.7f, 0.3f);

        UstawKolorGwiazd(wybuchPS, c);

        if (glowPS != null)
        {
            var glowMain = glowPS.main;
            glowMain.startColor = new Color(c.r, c.g, c.b, 0.005f);
        }

        // Dym ma przygaszoną barwę wybuchu, jakby odbijał jego światło
        if (dymPS != null)
        {
            var dymMain = dymPS.main;
            dymMain.startColor = new Color(c.r * 0.5f + 0.2f, c.g * 0.5f + 0.2f, c.b * 0.5f + 0.2f, 0.3f);
        }

        // Złota kurtyna ma zawsze własny kolor, więc nie jest tu zmieniana

        if (swiatloWybuchu != null) swiatloWybuchu.color = c;

        aktualnaPredkosc = predkoscPoczatkowa;
        czyLeci = true;
        wybuchOdpalony = false;

        // Odpala dźwięk syczącego lotu w górę
        if (zrodloLotu != null && dzwiekLotu != null)
        {
            zrodloLotu.clip = dzwiekLotu;
            zrodloLotu.Play();
        }

        smugaPS.Clear();
        smugaPS.Play();

        Destroy(gameObject, 8f);
    }
}