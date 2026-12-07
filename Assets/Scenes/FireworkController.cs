using System.Collections;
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

    [Header("Flight direction")]
    [Tooltip("Maximum tilt from straight up, in degrees. Every rocket of a salvo flies in a different direction, so the explosions do not overlap. 0 = all straight up.")]
    [Range(0f, 40f)] public float spreadAngle = 18f;

    [Header("Variety (every rocket is a little different)")]
    [Tooltip("Random change of the take-off speed, so the rockets explode at slightly different heights. 0.1 = plus/minus 10%. 0 = all the same.")]
    [Range(0f, 0.4f)] public float heightVariation = 0.1f;
    [Tooltip("Random change of the size of the explosion ball. 0.15 = plus/minus 15%. 0 = all the same.")]
    [Range(0f, 0.5f)] public float burstSizeVariation = 0.15f;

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

    [Header("Where rockets take off")]
    [Tooltip("Added to the position of the rack slot (Rocket_1...8) where a rocket starts. Use it if the rockets start too high or too low.")]
    public Vector3 slotSpawnOffset = Vector3.zero;

    [Header("Sounds")]
    [FormerlySerializedAs("dzwiekLotu")] public AudioClip flightSound;
    [FormerlySerializedAs("dzwiekWybuchu")] public AudioClip explosionSound;
    [Tooltip("Crackling of the sparks, played a moment after the bang. Louder when the charcoal or titanium effect is on.")]
    public AudioClip crackleSound;
    [Range(0f, 1f)] public float crackleVolume = 0.6f;
    public float crackleDelay = 0.5f;          // seconds after the bang
    private AudioSource flightSource;
    private AudioSource explosionSource;

    private float currentSpeed = 0f;
    private bool isFlying = false;
    private Vector3 flightDirection = Vector3.up;
    private static int launchCounter = 0;   // counts the launches, so that the directions are spread evenly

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
            transform.Translate(flightDirection * currentSpeed * Time.deltaTime, Space.World);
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
                    if (crackleSound != null) StartCoroutine(CrackleRoutine());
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

    // Crackle of the falling sparks: 3D sound at the place of the explosion, a little after the bang.
    IEnumerator CrackleRoutine()
    {
        Vector3 position = transform.position;
        Transform cam = Camera.main != null ? Camera.main.transform : null;
        float distance = cam != null ? Vector3.Distance(cam.position, position) : 0f;
        yield return new WaitForSeconds(distance / 343f + crackleDelay);   // speed of sound plus a short pause

        var go = new GameObject("Crackle");
        go.transform.position = position;
        var source = go.AddComponent<AudioSource>();
        source.clip = crackleSound;
        source.spatialBlend = 1f;
        source.minDistance = 5f;
        source.maxDistance = 120f;
        source.pitch = Random.Range(0.9f, 1.1f);   // so that several rockets do not sound identical
        source.volume = crackleVolume * ((charcoalEffect || sparksEffect) ? 1f : 0.5f);
        source.Play();
        Destroy(go, crackleSound.length / source.pitch + 0.2f);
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

    // switches all effects off (called by RocketAssembly when a rocket is rolled)
    public void ClearEffects()
    {
        charcoalEffect = false; strobeEffect = false; sparksEffect = false;
        RefreshIndicators();
    }

    void RefreshIndicators()
    {
        if (charcoalIndicator != null) charcoalIndicator.SetActive(charcoalEffect);
        if (strobeIndicator != null) strobeIndicator.SetActive(strobeEffect);
        if (sparksIndicator != null) sparksIndicator.SetActive(sparksEffect);
    }

    // Spawns a rocket from the launcher with the currently toggled effects.
    public void Launch(string color) { Launch(new[] { color }, charcoalEffect, strobeEffect, sparksEffect); }

    public void Launch(string color, bool withCharcoal, bool withStrobe, bool withSparks)
    {
        Launch(new[] { color }, withCharcoal, withStrobe, withSparks);
    }

    // Several colours: every star of the explosion gets one of them at random.
    public void Launch(string[] colors, bool withCharcoal, bool withStrobe, bool withSparks)
    {
        Launch(colors, withCharcoal, withStrobe, withSparks, null);
    }

    // slot = the place on the rack where the rocket takes off (null = near the launcher, like before)
    public void Launch(string[] colors, bool withCharcoal, bool withStrobe, bool withSparks, Transform slot)
    {
        if (!isLauncher) return;
        Vector3 startPosition;
        Quaternion startRotation;
        if (slot != null)
        {
            startPosition = slot.position + slotSpawnOffset;
            startRotation = transform.rotation;
        }
        else
        {
            startPosition = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
            startRotation = transform.rotation * Quaternion.Euler(Random.Range(-15f, 15f), 0, Random.Range(-15f, 15f));
        }
        GameObject newRocket = Instantiate(gameObject, startPosition, startRotation);
        FireworkController rocket = newRocket.GetComponent<FireworkController>();
        rocket.isLauncher = false;
        rocket.charcoalEffect = withCharcoal; rocket.strobeEffect = withStrobe; rocket.sparksEffect = withSparks;

        // every rocket flies in its own direction (golden-angle spread around the vertical)
        rocket.flightDirection = NextDirection();
        newRocket.transform.rotation = Quaternion.FromToRotation(Vector3.up, rocket.flightDirection) * startRotation;
        rocket.Fire(colors);
    }

    // The next flight direction: tilted from the vertical by up to spreadAngle, turned by the golden angle each time.
    Vector3 NextDirection()
    {
        if (spreadAngle <= 0.01f) return Vector3.up;
        float azimuth = launchCounter * 137.5f;
        launchCounter++;
        float tilt = spreadAngle * Random.Range(0.55f, 1f);
        return (Quaternion.Euler(0f, azimuth, 0f) * Quaternion.Euler(tilt, 0f, 0f) * Vector3.up).normalized;
    }

    // Several colours in one rocket: each star gets one of the colours at random (real particles of different colours).
    void SetMixedStarColor(ParticleSystem ps, Color[] colors)
    {
        int n = colors.Length;

        // a "fixed" gradient has hard colour bands, and a random pick along it chooses one colour for each star
        var starColors = new Gradient();
        starColors.mode = GradientMode.Fixed;
        var colorKeys = new GradientColorKey[n];
        for (int i = 0; i < n; i++)
        {
            Color c = colors[i];
            colorKeys[i] = new GradientColorKey(new Color(c.r * starBrightness, c.g * starBrightness, c.b * starBrightness, 1f), (i + 1f) / n);
        }
        starColors.SetKeys(colorKeys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

        var main = ps.main;
        var startColor = new ParticleSystem.MinMaxGradient(starColors);
        startColor.mode = ParticleSystemGradientMode.RandomColor;
        main.startColor = startColor;

        // over the lifetime the stars only fade (the colour itself comes from the start colour)
        var col = ps.colorOverLifetime; col.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Color.white, fadeStart),
                    new GradientColorKey(new Color(0.12f, 0.12f, 0.12f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.7f, fadeStart),
                    new GradientAlphaKey(0f, 1f) });
        col.color = fade;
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
    public void Fire(string color) { Fire(new[] { color }); }

    public void Fire(string[] colors)
    {
        trailPS.gameObject.SetActive(true);
        if (colors == null || colors.Length == 0) colors = new[] { "white" };

        Color[] starColors = new Color[colors.Length];
        Color c = Color.black;                      // for sky glow, smoke and light: the average of the colours
        for (int i = 0; i < colors.Length; i++)
        {
            starColors[i] = ElementColors.FromName(colors[i]);
            c += starColors[i];
        }
        c = new Color(c.r / colors.Length, c.g / colors.Length, c.b / colors.Length, 1f);
        var trailMain = trailPS.main; trailMain.startColor = new Color(1f, 0.7f, 0.3f); // golden tail
        if (starColors.Length == 1) SetStarColor(explosionPS, starColors[0]);
        else SetMixedStarColor(explosionPS, starColors);
        if (skyGlowPS != null) { var glowMain = skyGlowPS.main; glowMain.startColor = new Color(c.r, c.g, c.b, 0.005f); }
        if (smokePS != null) { var smokeMain = smokePS.main; smokeMain.startColor = new Color(c.r * 0.5f + 0.2f, c.g * 0.5f + 0.2f, c.b * 0.5f + 0.2f, 0.3f); }
        if (explosionLight != null) explosionLight.color = c;

        // bright colours (green, orange) get a weaker light, darker ones (red, blue) a stronger one
        float colorBrightness = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        peakLight = lightIntensity * Mathf.Clamp(referenceBrightness / Mathf.Max(0.05f, colorBrightness), 0.4f, 1.3f);

        // a little randomness: different height and different size of the ball for every rocket
        currentSpeed = initialSpeed * Random.Range(1f - heightVariation, 1f + heightVariation);
        if (burstSizeVariation > 0f)
        {
            var burstMain = explosionPS.main;
            burstMain.startSpeedMultiplier *= Random.Range(1f - burstSizeVariation, 1f + burstSizeVariation);
        }
        isFlying = true; exploded = false;
        if (flightSource != null && flightSound != null) { flightSource.clip = flightSound; flightSource.Play(); }
        trailPS.Clear(); trailPS.Play();
        Destroy(gameObject, 8f);
    }

    // ---- TEMPORARY legacy names, only for UnityEvent buttons in the old Canvas. ----
    // Delete these two methods once the old Canvas is removed.
    public void UstawKolorIOdpal(string kolor) { Launch(kolor); }
    public void PrzelaczWegiel() { ToggleCharcoal(); }
}