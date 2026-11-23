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
    private Light swiatloWybuchu; 
    private bool wybuchOdpalony = false;

    void Awake()
    {
        wybuchPS = transform.Find("Explosion").GetComponent<ParticleSystem>();
        smugaPS = transform.Find("smugarakiety").GetComponent<ParticleSystem>();
        
        Transform glowTransform = transform.Find("Explosion/SkyGlow");
        if (glowTransform != null) glowPS = glowTransform.GetComponent<ParticleSystem>();
        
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
                    if (glowPS != null) glowPS.Play(); 
                    if (swiatloWybuchu != null) swiatloWybuchu.intensity = silaSwiatla;

                    // Wyłącza dźwięk lotu i odpala wielki huk wybuchu
                    if (zrodloLotu != null) zrodloLotu.Stop();
                    if (zrodloWybuchu != null && dzwiekWybuchu != null)
                    {
                        zrodloWybuchu.PlayOneShot(dzwiekWybuchu);
                    }
                    
                    wybuchOdpalony = true;
                }
            }
        }

        if (wybuchOdpalony && swiatloWybuchu != null && swiatloWybuchu.intensity > 0)
        {
            swiatloWybuchu.intensity -= predkoscGasniecia * Time.deltaTime;
        }
    }

    public void UstawKolorIOdpal(string kolor)
    {
        if (!jestWyrzutnia) return; 

        // Losowe przesunięcie na boki (X i Z), Y zostaje bez zmian (na ziemi)
        Vector3 losowaPozycja = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));

        // Losowe wychylenie rakiety (do 15 stopni w każdą stronę)
        Quaternion losowyKat = transform.rotation * Quaternion.Euler(Random.Range(-15f, 15f), 0, Random.Range(-15f, 15f));

        GameObject nowaRakieta = Instantiate(gameObject, losowaPozycja, losowyKat);
        FireworkController skryptKlonu = nowaRakieta.GetComponent<FireworkController>();
        skryptKlonu.jestWyrzutnia = false;
        skryptKlonu.Wystrzel(kolor);
    }

    public void Wystrzel(string kolor)
    {
        smugaPS.gameObject.SetActive(true); 

        ParticleSystem.MainModule wybuchMain = wybuchPS.main;
        ParticleSystem.MainModule smugaMain = smugaPS.main;
        ParticleSystem.MainModule glowMain = new ParticleSystem.MainModule(); 
        if (glowPS != null) glowMain = glowPS.main;

        if (kolor == "red")
        {
            wybuchMain.startColor = Color.red;
            smugaMain.startColor = Color.red;
            if (glowPS != null) glowMain.startColor = Color.red;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.red;
        }
        else if (kolor == "orange")
        {
            Color pomaranczowy = new Color(1f, 0.5f, 0f);
            wybuchMain.startColor = pomaranczowy;
            smugaMain.startColor = pomaranczowy;
            if (glowPS != null) glowMain.startColor = pomaranczowy;
            if (swiatloWybuchu != null) swiatloWybuchu.color = pomaranczowy;
        }
        else if (kolor == "green")
        {
            wybuchMain.startColor = Color.green;
            smugaMain.startColor = Color.green;
            if (glowPS != null) glowMain.startColor = Color.green;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.green;
        }
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            smugaMain.startColor = Color.blue;
            if (glowPS != null) glowMain.startColor = Color.blue;
            if (swiatloWybuchu != null) swiatloWybuchu.color = Color.blue;
        }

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