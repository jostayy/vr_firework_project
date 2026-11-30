using UnityEngine;
using UnityEngine.Serialization;

public enum FireworkEffect { Charcoal, Strobe, Sparks }

public class FireworkController : MonoBehaviour
{
    [Header("Is this the original launcher on the ground?")]
    [FormerlySerializedAs("jestWyrzutnia")] public bool isLauncher = true;

    [Header("Flight")]
    [FormerlySerializedAs("predkoscPoczatkowa")] public float initialSpeed = 15f;
    [FormerlySerializedAs("hamowanie")] public float deceleration = 7f;

    [Header("Explosion light")]
    [FormerlySerializedAs("silaSwiatla")] public float lightIntensity = 0.8f;       // flash peak (1-2 is already very strong)
    [FormerlySerializedAs("czasNarastania")] public float lightRiseTime = 0.12f;    // seconds the light takes to rise to its peak
    [FormerlySerializedAs("predkoscGasniecia")] public float lightFadeSpeed = 1.6f; // how fast it fades (intensity units per second)
    [Tooltip("Colours are matched to this brightness: green and orange are brighter than red, so they get a weaker light")]
    [FormerlySerializedAs("referencyjnaJasnosc")] public float referenceBrightness = 0.5f;

    [Header("Star look")]
    [Range(0.3f, 1f)] [FormerlySerializedAs("jasnoscGwiazd")] public float starBrightness = 1f;      // 1 = full colour, less = darker
    [Range(0.1f, 0.9f)] [FormerlySerializedAs("poczatekGasniecia")] public float fadeStart = 0.6f;   // when stars start to fade (fraction of lifetime)
    [Range(0f, 1f)] [FormerlySerializedAs("rozjasnieniePoczatku")] public float initialWhiteMix = 0.35f; // 0 = stars start in colour, 1 = white flash at the start

    [Header("Effects (can be combined)")]
    [FormerlySerializedAs("weglowyEfekt")] public bool charcoalEffect = false;
    [FormerlySerializedAs("strobeEfekt")] public bool strobeEffect = false;
    [FormerlySerializedAs("iskryEfekt")] public bool sparksEffect = false;
    [FormerlySerializedAs("wskaznikWegla")] public GameObject charcoalIndicator;
    [FormerlySerializedAs("wskaznikStrobe")] public GameObject strobeIndicator;
    [FormerlySerializedAs("wskaznikIskry")] public GameObject sparksIndicator;

    [Header("Sounds")]
    [FormerlySerializedAs("dzwiekLotu")] public AudioClip flightSound;
    [FormerlySerializedAs("dzwiekWybuchu")] public AudioClip explosionSound;
    private AudioSource flightSource;
    private AudioSource explosionSource;

    private float currentSpeed = 0f;
    private bool isFlying = false;

    private ParticleSystem explosionPS;
    private ParticleSystem trailPS;
    private ParticleSystem skyGlowPS;
    private ParticleSystem smokePS;
    private ParticleSystem charcoalPS;   // Explosion/GoldenCurtain
    private ParticleSystem strobePS;     // Explosion/Strobe
    private ParticleSystem sparksPS;     // Explosion/TitaniumSparks
    private Light explosionLight;
    private bool exploded = false;

    // light flash: rises, then fades
    private bool lightActive = false;
    private float lightStartTime = 0f;
    private float peakLight = 0.8f;      // flash peak for this colour (after brightness matching)

    // Finds a child particle system by path; tries the new English name first, then the old Polish one.
    ParticleSystem FindParticles(params string[] paths)
    {
        foreach (string path in paths)
        {
            Transform t = transform.Find(path);
            if (t != null) return t.GetComponent<ParticleSystem>();
        }
        return null;
    }

    void Awake()
    {
        explosionPS = FindParticles("Explosion");
        trailPS = FindParticles("RocketTrail", "smugarakiety");
        if (explosionPS == null || trailPS == null)
        {
            Debug.LogError("FireworkController needs children 'Explosion' and 'RocketTrail' with Particle Systems.", this);
            enabled = false;
            return;
        }

        skyGlowPS = FindParticles("Explosion/SkyGlow");
        smokePS = FindParticles("Explosion/Smoke", "Explosion/Dym");
        charcoalPS = FindParticles("Explosion/GoldenCurtain", "Explosion/ZlotaKurtyna");
        strobePS = FindParticles("Explosion/Strobe");
        sparksPS = FindParticles("Explosion/TitaniumSparks", "Explosion/IskryTytan");

        explosionLight = GetComponent<Light>();
        if (explosionLight != null) explosionLight.intensity = 0f;

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length >= 2) { flightSource = sources[0]; explosionSource = sources[1]; }

        trailPS.Stop(); explosionPS.Stop();
        if (skyGlowPS != null) skyGlowPS.Stop();
        if (smokePS != null) smokePS.Stop();
        if (charcoalPS != null) charcoalPS.Stop();
        if (strobePS != null) strobePS.Stop();
        if (sparksPS != null) sparksPS.Stop();
        RefreshIndicators();
    }

    void Update()
    {
        if (!isLauncher && isFlying)
        {
            transform.Translate(Vector3.up * currentSpeed * Time.deltaTime, Space.World);
            if (currentSpeed > 0) { currentSpeed -= deceleration * Time.deltaTime; }
            else
            {
                currentSpeed = 0; isFlying = false;
                if (!exploded)
                {
                    trailPS.gameObject.SetActive(false);
                    explosionPS.Play(false);   // false = do not start the children
                    if (skyGlowPS != null) skyGlowPS.Play();
                    if (smokePS != null) smokePS.Play();
                    if (charcoalEffect && charcoalPS != null) charcoalPS.Play();
                    if (strobeEffect && strobePS != null) strobePS.Play();
                    if (sparksEffect && sparksPS != null) sparksPS.Play();
                    if (explosionLight != null) { lightStartTime = Time.time; lightActive = true; }

                    if (flightSource != null) flightSource.Stop();
                    if (explosionSource != null && explosionSound != null)
                    {
                        Transform cam = Camera.main != null ? Camera.main.transform : null;
                        float distance = cam != null ? Vector3.Distance(cam.position, transform.position) : 0f;
                        explosionSource.clip = explosionSound;
                        explosionSource.PlayDelayed(distance / 343f);   // speed of sound delay
                    }
                    exploded = true;
                }
            }
        }

        // flash: gentle rise to the peak, then fade out
        if (lightActive && explosionLight != null)
        {
            float t = Time.time - lightStartTime;
            float value;
            if (t < lightRiseTime)
                value = peakLight * (t / Mathf.Max(0.0001f, lightRiseTime));
            else
                value = Mathf.Max(0f, peakLight - (t - lightRiseTime) * lightFadeSpeed);

            explosionLight.intensity = value;
            if (t > lightRiseTime && value <= 0f) lightActive = false;
        }
    }

    public void ToggleEffect(FireworkEffect effect)
    {
        switch (effect)
        {
            case FireworkEffect.Charcoal: charcoalEffect = !charcoalEffect; break;
            case FireworkEffect.Strobe:   strobeEffect = !strobeEffect; break;
            case FireworkEffect.Sparks:   sparksEffect = !sparksEffect; break;
        }
        RefreshIndicators();
    }
    public void ToggleCharcoal() { ToggleEffect(FireworkEffect.Charcoal); }

    void RefreshIndicators()
    {
        if (charcoalIndicator != null) charcoalIndicator.SetActive(charcoalEffect);
        if (strobeIndicator != null) strobeIndicator.SetActive(strobeEffect);
        if (sparksIndicator != null) sparksIndicator.SetActive(sparksEffect);
    }

    // Spawns a rocket from the launcher with the currently toggled effects.
    public void Launch(string color) { Launch(color, charcoalEffect, strobeEffect, sparksEffect); }

    public void Launch(string color, bool withCharcoal, bool withStrobe, bool withSparks)
    {
        if (!isLauncher) return;
        Vector3 randomPosition = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
        Quaternion randomTilt = transform.rotation * Quaternion.Euler(Random.Range(-15f, 15f), 0, Random.Range(-15f, 15f));
        GameObject newRocket = Instantiate(gameObject, randomPosition, randomTilt);
        FireworkController rocket = newRocket.GetComponent<FireworkController>();
        rocket.isLauncher = false;
        rocket.charcoalEffect = withCharcoal; rocket.strobeEffect = withStrobe; rocket.sparksEffect = withSparks;
        rocket.Fire(color);
    }

    static Color ColorFromName(string name)
    {
        switch (name)
        {
            case "red":    return new Color(1f, 0.15f, 0.1f);
            case "orange": return new Color(1f, 0.5f, 0.1f);
            case "green":  return new Color(0.2f, 1f, 0.3f);
            case "blue":   return new Color(0.25f, 0.5f, 1f);
            default:       return Color.white;
        }
    }

    void SetStarColor(ParticleSystem ps, Color c)
    {
        var main = ps.main; main.startColor = Color.white;
        var col = ps.colorOverLifetime; col.enabled = true;

        Color bright = new Color(c.r * starBrightness, c.g * starBrightness, c.b * starBrightness, 1f);
        Color dark = new Color(c.r * 0.12f, c.g * 0.12f, c.b * 0.12f, 1f);

        var g = new Gradient();
        Color start = Color.Lerp(c, Color.white, initialWhiteMix);
        g.SetKeys(
            new[] { new GradientColorKey(start, 0f),
                    new GradientColorKey(bright, 0.15f),
                    new GradientColorKey(bright, fadeStart),
                    new GradientColorKey(dark, 1f) },
            new[] { new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.7f, fadeStart),
                    new GradientAlphaKey(0f, 1f) });
        col.color = g;
    }

    // Starts the flight of this rocket (called on the spawned copy).
    public void Fire(string color)
    {
        trailPS.gameObject.SetActive(true);
        Color c = ColorFromName(color);
        var trailMain = trailPS.main; trailMain.startColor = new Color(1f, 0.7f, 0.3f); // golden tail
        SetStarColor(explosionPS, c);
        if (skyGlowPS != null) { var glowMain = skyGlowPS.main; glowMain.startColor = new Color(c.r, c.g, c.b, 0.005f); }
        if (smokePS != null) { var smokeMain = smokePS.main; smokeMain.startColor = new Color(c.r * 0.5f + 0.2f, c.g * 0.5f + 0.2f, c.b * 0.5f + 0.2f, 0.3f); }
        if (explosionLight != null) explosionLight.color = c;

        // bright colours (green, orange) get a weaker light, darker ones (red, blue) a stronger one
        float colorBrightness = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        peakLight = lightIntensity * Mathf.Clamp(referenceBrightness / Mathf.Max(0.05f, colorBrightness), 0.4f, 1.3f);

        currentSpeed = initialSpeed; isFlying = true; exploded = false;
        if (flightSource != null && flightSound != null) { flightSource.clip = flightSound; flightSource.Play(); }
        trailPS.Clear(); trailPS.Play();
        Destroy(gameObject, 8f);
    }

    // ---- TEMPORARY legacy names, only for UnityEvent buttons in the old Canvas. ----
    // Delete these two methods once the old Canvas is removed.
    public void UstawKolorIOdpal(string kolor) { Launch(kolor); }
    public void PrzelaczWegiel() { ToggleCharcoal(); }
}