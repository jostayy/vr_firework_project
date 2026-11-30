using UnityEngine;

public enum EfektFajerwerku { Wegiel, Strobe, Iskry }

public class FireworkController : MonoBehaviour
{
    [Header("Czy to oryginał na ziemi?")]
    public bool jestWyrzutnia = true;

    [Header("Ustawienia Lotu")]
    public float predkoscPoczatkowa = 15f;
    public float hamowanie = 7f;

    [Header("Światło Wybuchu")]
    public float silaSwiatla = 0.8f;          // szczyt błysku (1-2 to już bardzo mocno)
    public float czasNarastania = 0.12f;      // ile sekund światło "rozbłyska" do szczytu
    public float predkoscGasniecia = 1.6f;    // jak szybko gaśnie (jednostki intensywności na sekundę)
    [Tooltip("Do tej jasności wyrównujemy kolory: zielony i pomarańczowy są jaśniejsze od czerwonego, więc dostają słabsze światło")]
    public float referencyjnaJasnosc = 0.5f;

    [Header("Wygląd gwiazd")]
    [Range(0.3f, 1f)] public float jasnoscGwiazd = 1f;          // 1 = pełny kolor, mniej = ciemniej
    [Range(0.1f, 0.9f)] public float poczatekGasniecia = 0.6f;  // kiedy zaczynają gasnąć (ułamek życia)
    [Range(0f, 1f)] public float rozjasnieniePoczatku = 0.35f;  // 0 = gwiazdy od razu w kolorze, 1 = biały błysk na starcie

    [Header("Efekty (można łączyć)")]
    public bool weglowyEfekt = false;
    public bool strobeEfekt = false;
    public bool iskryEfekt = false;
    public GameObject wskaznikWegla;
    public GameObject wskaznikStrobe;
    public GameObject wskaznikIskry;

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
    private ParticleSystem kurtynaPS;   // Explosion/ZlotaKurtyna
    private ParticleSystem strobePS;    // Explosion/Strobe
    private ParticleSystem iskryPS;     // Explosion/IskryTytan
    private Light swiatloWybuchu;
    private bool wybuchOdpalony = false;

    // błysk światła: narasta, potem gaśnie
    private bool swiatloAktywne = false;
    private float swiatloStart = 0f;
    private float szczytSwiatla = 0.8f;   // szczyt błysku dla tego koloru (po wyrównaniu jasności)

    ParticleSystem Znajdz(string sciezka)
    {
        Transform t = transform.Find(sciezka);
        return t != null ? t.GetComponent<ParticleSystem>() : null;
    }

    void Awake()
    {
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        glowPS = Znajdz("Explosion/SkyGlow");
        dymPS = Znajdz("Explosion/Dym");
        kurtynaPS = Znajdz("Explosion/ZlotaKurtyna");
        strobePS = Znajdz("Explosion/Strobe");
        iskryPS = Znajdz("Explosion/IskryTytan");

        swiatloWybuchu = GetComponent<Light>();
        if (swiatloWybuchu != null) swiatloWybuchu.intensity = 0f;

        AudioSource[] glosniki = GetComponents<AudioSource>();
        if (glosniki.Length >= 2) { zrodloLotu = glosniki[0]; zrodloWybuchu = glosniki[1]; }

        smugaPS.Stop(); wybuchPS.Stop();
        if (glowPS != null) glowPS.Stop();
        if (dymPS != null) dymPS.Stop();
        if (kurtynaPS != null) kurtynaPS.Stop();
        if (strobePS != null) strobePS.Stop();
        if (iskryPS != null) iskryPS.Stop();
        OdswiezWskazniki();
    }

    void Update()
    {
        if (!jestWyrzutnia && czyLeci)
        {
            transform.Translate(Vector3.up * aktualnaPredkosc * Time.deltaTime, Space.World);
            if (aktualnaPredkosc > 0) { aktualnaPredkosc -= hamowanie * Time.deltaTime; }
            else
            {
                aktualnaPredkosc = 0; czyLeci = false;
                if (!wybuchOdpalony)
                {
                    smugaPS.gameObject.SetActive(false);
                    wybuchPS.Play(false);   // false = nie odpalaj dzieci
                    if (glowPS != null) glowPS.Play();
                    if (dymPS != null) dymPS.Play();
                    if (weglowyEfekt && kurtynaPS != null) kurtynaPS.Play();
                    if (strobeEfekt && strobePS != null) strobePS.Play();
                    if (iskryEfekt && iskryPS != null) iskryPS.Play();
                    if (swiatloWybuchu != null) { swiatloStart = Time.time; swiatloAktywne = true; }

                    if (zrodloLotu != null) zrodloLotu.Stop();
                    if (zrodloWybuchu != null && dzwiekWybuchu != null)
                    {
                        Transform kam = Camera.main != null ? Camera.main.transform : null;
                        float dystans = kam != null ? Vector3.Distance(kam.position, transform.position) : 0f;
                        zrodloWybuchu.clip = dzwiekWybuchu;
                        zrodloWybuchu.PlayDelayed(dystans / 343f);
                    }
                    wybuchOdpalony = true;
                }
            }
        }

        // błysk: łagodne narastanie do szczytu, potem wygaszanie
        if (swiatloAktywne && swiatloWybuchu != null)
        {
            float t = Time.time - swiatloStart;
            float wartosc;
            if (t < czasNarastania)
                wartosc = szczytSwiatla * (t / Mathf.Max(0.0001f, czasNarastania));
            else
                wartosc = Mathf.Max(0f, szczytSwiatla - (t - czasNarastania) * predkoscGasniecia);

            swiatloWybuchu.intensity = wartosc;
            if (t > czasNarastania && wartosc <= 0f) swiatloAktywne = false;
        }
    }

    public void PrzelaczEfekt(EfektFajerwerku efekt)
    {
        switch (efekt)
        {
            case EfektFajerwerku.Wegiel: weglowyEfekt = !weglowyEfekt; break;
            case EfektFajerwerku.Strobe: strobeEfekt = !strobeEfekt; break;
            case EfektFajerwerku.Iskry:  iskryEfekt = !iskryEfekt; break;
        }
        OdswiezWskazniki();
    }
    public void PrzelaczWegiel() { PrzelaczEfekt(EfektFajerwerku.Wegiel); }

    void OdswiezWskazniki()
    {
        if (wskaznikWegla != null) wskaznikWegla.SetActive(weglowyEfekt);
        if (wskaznikStrobe != null) wskaznikStrobe.SetActive(strobeEfekt);
        if (wskaznikIskry != null) wskaznikIskry.SetActive(iskryEfekt);
    }

    public void UstawKolorIOdpal(string kolor) { UstawKolorIOdpal(kolor, weglowyEfekt, strobeEfekt, iskryEfekt); }

    public void UstawKolorIOdpal(string kolor, bool zWeglem, bool zeStrobe, bool zIskrami)
    {
        if (!jestWyrzutnia) return;
        Vector3 losowaPozycja = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
        Quaternion losowyKat = transform.rotation * Quaternion.Euler(Random.Range(-15f, 15f), 0, Random.Range(-15f, 15f));
        GameObject nowaRakieta = Instantiate(gameObject, losowaPozycja, losowyKat);
        FireworkController s = nowaRakieta.GetComponent<FireworkController>();
        s.jestWyrzutnia = false;
        s.weglowyEfekt = zWeglem; s.strobeEfekt = zeStrobe; s.iskryEfekt = zIskrami;
        s.Wystrzel(kolor);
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
        var main = ps.main; main.startColor = Color.white;
        var col = ps.colorOverLifetime; col.enabled = true;

        Color jasny = new Color(c.r * jasnoscGwiazd, c.g * jasnoscGwiazd, c.b * jasnoscGwiazd, 1f);
        Color ciemny = new Color(c.r * 0.12f, c.g * 0.12f, c.b * 0.12f, 1f);

        var g = new Gradient();
        Color start = Color.Lerp(c, Color.white, rozjasnieniePoczatku);
        g.SetKeys(
            new[] { new GradientColorKey(start, 0f),
                    new GradientColorKey(jasny, 0.15f),
                    new GradientColorKey(jasny, poczatekGasniecia),
                    new GradientColorKey(ciemny, 1f) },
            new[] { new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.7f, poczatekGasniecia),
                    new GradientAlphaKey(0f, 1f) });
        col.color = g;
    }

    public void Wystrzel(string kolor)
    {
        smugaPS.gameObject.SetActive(true);
        Color c = KolorZNazwy(kolor);
        var smugaMain = smugaPS.main; smugaMain.startColor = new Color(1f, 0.7f, 0.3f); // złoty ogon
        UstawKolorGwiazd(wybuchPS, c);
        if (glowPS != null) { var glowMain = glowPS.main; glowMain.startColor = new Color(c.r, c.g, c.b, 0.005f); }
        if (dymPS != null) { var dymMain = dymPS.main; dymMain.startColor = new Color(c.r*0.5f+0.2f, c.g*0.5f+0.2f, c.b*0.5f+0.2f, 0.3f); }
        if (swiatloWybuchu != null) swiatloWybuchu.color = c;

        // jasne kolory (zielony, pomarańczowy) dostają słabsze światło, ciemniejsze (czerwony, niebieski) mocniejsze
        float jasnoscKoloru = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        szczytSwiatla = silaSwiatla * Mathf.Clamp(referencyjnaJasnosc / Mathf.Max(0.05f, jasnoscKoloru), 0.4f, 1.3f);

        aktualnaPredkosc = predkoscPoczatkowa; czyLeci = true; wybuchOdpalony = false;
        if (zrodloLotu != null && dzwiekLotu != null) { zrodloLotu.clip = dzwiekLotu; zrodloLotu.Play(); }
        smugaPS.Clear(); smugaPS.Play();
        Destroy(gameObject, 8f);
    }
}