using System.Collections;
using TMPro;
using UnityEngine;

// In-game hints without a HUD: two wooden boards (workshop + launch site) whose text follows
// the current step, and one soft light that moves to the object to use next.
public class HintManager : MonoBehaviour
{
    [System.Serializable]
    public class Board
    {
        public GameObject root;     // the whole board (hidden when it has nothing to say)
        public TMP_Text text;       // world-space TextMeshPro on the board
        [HideInInspector] public string shown;
        [HideInInspector] public Coroutine running;
    }

    public RocketAssembly assembly;

    [Header("Boards")]
    public Board workshopBoard;     // near the table: choose, roll, transport
    public Board launchBoard;       // at the launch site / pads: teleport, launch
    public Board welcomeBoard;      // optional: a separate welcome board that fades away after the intro
    public Board infoBoard;         // optional: permanent "how to control" board, appears when the welcome ends
    [TextArea(1, 3)] public string infoText = "";   // leave empty to keep the text typed on the board itself

    [Header("Objects the guide light points to (all optional)")]
    public Transform paperTarget;       // the paper (roll)
    public Transform transportTarget;   // TRANSPORT button
    public Transform padTarget;         // the pad to teleport to
    public Transform launchTarget;      // LAUNCH button

    [Header("Text look (applied to both boards)")]
    public Color textColor = new Color(1f, 0.95f, 0.8f);
    public bool boldText = true;
    [Range(0f, 1f)] public float outlineWidth = 0.2f;
    public Color outlineColor = new Color(0.05f, 0.03f, 0.02f);

    [Header("Guide light")]
    public bool useGuideLight = true;
    public Color lightColor = new Color(1f, 0.78f, 0.45f);
    public float lightRange = 3f;
    public float lightIntensity = 2.5f;
    public float lightHeight = 0.25f;     // above the top of the target object
    public float pulseSpeed = 2.2f;
    public float orbSize = 0.12f;         // visible glowing ember (metres)

    [Header("Element cards (look at a container to see what it is)")]
    [Tooltip("While the player looks at a salt or effect container, the workshop board shows a small card about the element.")]
    public bool showElementCards = true;
    public float cardLinger = 0.5f;       // seconds the card stays after the player looks away
    public float cardMaxDistance = 30f;

    [Header("Texts (edit here, or set them from the language toggle)")]
    [TextArea(1, 3)] public string welcomeText = "Welcome to the Fireworks Workshop!\nIn real life this is dangerous.\nHere you can try it safely.";
    [TextArea(1, 3)] public string controlsText = "Look at an object and press the button\nto use it";
    public float welcomeSeconds = 7f;   // how long each welcome page is shown (skipped as soon as you start)
    [TextArea(1, 3)] public string pickText = "Choose up to 3 salts\n(you can add an effect too)";
    [TextArea(1, 3)] public string rollText = "Click the paper to roll the rocket";
    [TextArea(1, 3)] public string transportText = "Press TRANSPORT to carry\nthe rockets to the launch site";
    [TextArea(1, 3)] public string carryingText = "Carrying the rockets...";
    [TextArea(1, 3)] public string goToPadText = "Move at least 10 m away\nfrom the launch site";
    [TextArea(1, 3)] public string pressLaunchText = "Press LAUNCH";
    [TextArea(1, 3)] public string launchingText = "Enjoy the show!";
    [TextArea(1, 3)] public string padTipText = "Look down and step on a pad\nto watch from another place";
    public float padTipSeconds = 12f;   // shown once, after the first launch

    enum Stage { Welcome, Controls, Pick, Roll, Transport, Carrying, GoToPad, PressLaunch, Launching, PadTip }

    Stage stage;
    Light guide;
    Transform orb;
    Material orbMaterial;
    Transform guideTarget;
    float checkTimer;
    float vis;            // 0..1 fade of the guide
    bool placed;
    bool launchedOnce, padTipDone, welcomeDone;
    bool lastFinnish;
    float startTime;
    float padTipUntil;
    float cardCheck;
    float cardUntil;
    bool cardOn;

    void Awake()
    {
        if (assembly == null) assembly = FindFirstObjectByType<RocketAssembly>();

        StyleBoard(workshopBoard);
        StyleBoard(launchBoard);
        StyleBoard(welcomeBoard);
        StyleBoard(infoBoard);
        if (string.IsNullOrEmpty(infoText) && HasBoard(infoBoard)) infoText = infoBoard.text.text;

        if (useGuideLight)
        {
            var go = new GameObject("HintGuideLight");
            go.transform.SetParent(transform, false);
            guide = go.AddComponent<Light>();
            guide.type = LightType.Point;
            guide.color = lightColor;
            guide.range = lightRange;
            guide.intensity = 0f;
            guide.shadows = LightShadows.None;

            // a small glowing crystal that spins above the next object to use
            var o = new GameObject("HintCrystal");
            o.transform.SetParent(guide.transform, false);
            o.transform.localScale = Vector3.zero;
            o.AddComponent<MeshFilter>().sharedMesh = BuildCrystalMesh();
            var rend = o.AddComponent<MeshRenderer>();
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;
            orbMaterial = new Material(Shader.Find("Standard"));
            orbMaterial.color = lightColor * 0.5f;
            orbMaterial.SetFloat("_Glossiness", 0.2f);
            orbMaterial.EnableKeyword("_EMISSION");
            orbMaterial.SetColor("_EmissionColor", Color.black);
            rend.sharedMaterial = orbMaterial;
            orb = o.transform;
        }
    }

    [ContextMenu("Add texts to LocalizationManager")]
    void FillTranslations()
    {
        Loc.FillInScene();
    }

    // flat-shaded double pyramid (gem) of height 2 and width 1.2
    static Mesh BuildCrystalMesh()
    {
        Vector3 top = new Vector3(0f, 1f, 0f), bottom = new Vector3(0f, -1f, 0f);
        Vector3[] ring =
        {
            new Vector3(0.6f, 0f, 0f), new Vector3(0f, 0f, 0.6f),
            new Vector3(-0.6f, 0f, 0f), new Vector3(0f, 0f, -0.6f)
        };
        var verts = new System.Collections.Generic.List<Vector3>();
        var tris = new System.Collections.Generic.List<int>();
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = ring[i], q = ring[(i + 1) % 4];
            AddTri(verts, tris, top, p, q);
            AddTri(verts, tris, bottom, p, q);
        }
        var mesh = new Mesh { name = "HintCrystal" };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // adds a triangle whose front side faces away from the origin
    static void AddTri(System.Collections.Generic.List<Vector3> verts, System.Collections.Generic.List<int> tris, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 n = Vector3.Cross(b - a, c - a);
        Vector3 centre = (a + b + c) / 3f;
        if (Vector3.Dot(n, centre) < 0f) { Vector3 t = b; b = c; c = t; }
        int i = verts.Count;
        verts.Add(a); verts.Add(b); verts.Add(c);
        tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
    }

    void Start()
    {
        startTime = Time.time;
        stage = Compute();
        ApplyStage(true);
    }

    void Update()
    {
        if (assembly == null) return;

        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.2f;
            Stage s = Compute();
            bool finnish = Loc.IsFinnish;
            if (s != stage)
            {
                stage = s;
                lastFinnish = finnish;
                if (!cardOn) ApplyStage(false);   // while a card is shown, the hint comes back when the card ends
            }
            else if (finnish != lastFinnish)
            {
                lastFinnish = finnish;   // the language was switched: show the same stage in the other language
                if (!cardOn) ApplyStage(false);
            }
        }
        UpdateCard();
        UpdateGuideLight();
    }

    // ---- element cards: look at a container, the workshop board tells what it is ----
    void UpdateCard()
    {
        if (!showElementCards || !HasBoard(workshopBoard)) return;
        cardCheck -= Time.deltaTime;
        if (cardCheck > 0f) return;
        cardCheck = 0.1f;

        string text = (stage == Stage.Pick || stage == Stage.Roll) ? LookedAtCard() : null;
        if (text != null)
        {
            cardUntil = Time.time + cardLinger;
            cardOn = true;
            Show(workshopBoard, text, false);
        }
        else if (cardOn && Time.time > cardUntil)
        {
            cardOn = false;
            ApplyStage(false);   // the normal hint of the current step is back
        }
    }

    // The text of the card for the container in the middle of the view (null = not looking at a container).
    string LookedAtCard()
    {
        Camera cam = Camera.main;
        if (cam == null) return null;

        Ray ray;
#if UNITY_EDITOR
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null) ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        else
#endif
        ray = new Ray(cam.transform.position, cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, cardMaxDistance)) return null;

        string key = null;
        Color color = Color.white;
        var salt = hit.collider.GetComponentInParent<ElementContainer>();
        if (salt != null)
        {
            key = SaltKey(salt.color);
            color = ElementColors.FromName(salt.color);
        }
        else
        {
            var fx = hit.collider.GetComponentInParent<EffectContainer>();
            if (fx != null)
            {
                key = fx.effect == FireworkEffect.Strobe ? "Element_MgAl"
                    : fx.effect == FireworkEffect.Sparks ? "Element_Ti" : "Element_C";
                color = fx.effectColor;
            }
        }
        if (key == null) return null;

        string text = Loc.Tr(key, Loc.En(key));
        // the first line (symbol and name) in the colour of the element
        int nl = text.IndexOf('\n');
        string first = nl < 0 ? text : text.Substring(0, nl);
        string rest = nl < 0 ? string.Empty : text.Substring(nl);
        float max = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
        Color shown = max > 0.01f ? color / max : Color.white;   // full brightness so it reads well on the dark board
        shown.a = 1f;
        return "<color=#" + ColorUtility.ToHtmlStringRGB(shown) + ">" + first + "</color>" + rest;
    }

    static string SaltKey(string color)
    {
        switch (color)
        {
            case "red":    return "Element_Sr";
            case "orange": return "Element_Ca";
            case "yellow": return "Element_Na";
            case "green":  return "Element_Ba";
            case "blue":   return "Element_Cu";
            case "violet": return "Element_K";
            case "pink":   return "Element_Li";
        }
        return null;
    }

    Stage Compute()
    {
        if (assembly == null) return Stage.Pick;

        // the welcome pages end as soon as the player starts doing something
        if (assembly.SelectedCount > 0 || assembly.RackCount > 0 || assembly.SiteCount > 0 || assembly.IsLaunching)
            welcomeDone = true;

        if (assembly.IsLaunching) { launchedOnce = true; return Stage.Launching; }
        if (assembly.IsCarrying) return Stage.Carrying;
        if (assembly.SelectedCount > 0) return Stage.Roll;
        if (assembly.RackCount > 0)
        {
            if (assembly.launchSite != null) return Stage.Transport;
            return assembly.PlayerIsSafe ? Stage.PressLaunch : Stage.GoToPad;
        }
        if (assembly.SiteCount > 0)
            return assembly.PlayerIsSafe ? Stage.PressLaunch : Stage.GoToPad;

        if (!welcomeDone)
        {
            float elapsed = Time.time - startTime;
            if (elapsed < welcomeSeconds) return Stage.Welcome;
            if (elapsed < welcomeSeconds * 2f) return Stage.Controls;
            welcomeDone = true;
        }

        if (launchedOnce && !padTipDone)
        {
            if (padTipUntil <= 0f) padTipUntil = Time.time + padTipSeconds;
            if (Time.time < padTipUntil) return Stage.PadTip;
            padTipDone = true;
        }
        return Stage.Pick;
    }

    void StyleBoard(Board b)
    {
        if (!HasBoard(b)) return;
        TMP_Text t = b.text;
        t.color = textColor;
        if (boldText) t.fontStyle |= FontStyles.Bold;
        t.outlineWidth = outlineWidth;
        t.outlineColor = (Color32)outlineColor;
    }

    static bool HasBoard(Board b) { return b != null && b.root != null && b.text != null; }

    void ApplyStage(bool instant)
    {
        // the launch stages use the launch board; without one they use the workshop board
        Board launchOrWorkshop = HasBoard(launchBoard) ? launchBoard : workshopBoard;
        Board other = launchOrWorkshop == workshopBoard ? launchBoard : workshopBoard;

        // the welcome board only stays during the welcome pages
        bool welcomeStage = stage == Stage.Welcome || stage == Stage.Controls;
        if (!welcomeStage) Show(welcomeBoard, null, instant);
        Show(infoBoard, welcomeStage ? null : Loc.Tr("Hint_Info", infoText), instant);   // the info board appears when the welcome is over
        Board intro = HasBoard(welcomeBoard) ? welcomeBoard : workshopBoard;

        switch (stage)
        {
            case Stage.Welcome:
                Show(intro, Loc.Tr("Hint_Welcome", welcomeText), instant);
                if (intro != workshopBoard) Show(workshopBoard, null, instant);
                Show(launchBoard, null, instant); guideTarget = null; break;
            case Stage.Controls:
                Show(intro, Loc.Tr("Hint_Controls", controlsText), instant);
                if (intro != workshopBoard) Show(workshopBoard, null, instant);
                Show(launchBoard, null, instant); guideTarget = null; break;
            case Stage.Pick:        Show(workshopBoard, Loc.Tr("Hint_Pick", pickText), instant);      Show(launchBoard, null, instant); guideTarget = null; break;
            case Stage.Roll:        Show(workshopBoard, Loc.Tr("Hint_Roll", rollText), instant);      Show(launchBoard, null, instant); guideTarget = paperTarget; break;
            case Stage.Transport:   Show(workshopBoard, Loc.Tr("Hint_Transport", transportText), instant); Show(launchBoard, null, instant); guideTarget = transportTarget; break;
            case Stage.Carrying:    Show(workshopBoard, Loc.Tr("Hint_Carrying", carryingText), instant);  Show(launchBoard, null, instant); guideTarget = null; break;
            case Stage.GoToPad:     Show(launchOrWorkshop, Loc.Tr("Hint_GoToPad", goToPadText), instant);     Show(other, null, instant); guideTarget = padTarget; break;
            case Stage.PressLaunch: Show(launchOrWorkshop, Loc.Tr("Hint_PressLaunch", pressLaunchText), instant); Show(other, null, instant); guideTarget = launchTarget; break;
            case Stage.PadTip:      Show(workshopBoard, Loc.Tr("Hint_PadTip", padTipText), instant);    Show(launchBoard, null, instant); guideTarget = padTarget; break;
            case Stage.Launching:   Show(launchOrWorkshop, Loc.Tr("Hint_Launching", launchingText), instant);   Show(other, null, instant); guideTarget = padTarget; break;
        }
    }

    // text == null hides the board
    void Show(Board b, string text, bool instant)
    {
        if (b == null || b.root == null || b.text == null) return;

        if (text == null)
        {
            if (b.running != null) StopCoroutine(b.running);
            b.running = null;
            if (!instant && b.root.activeSelf && b.shown != null)
            {
                b.shown = null;                       // fade the text out, then switch the board off
                b.running = StartCoroutine(FadeOut(b));
            }
            else
            {
                b.root.SetActive(false);
                b.shown = null;
            }
            return;
        }

        if (instant || !b.root.activeSelf || b.shown == null)
        {
            if (b.running != null) StopCoroutine(b.running);
            b.running = null;
            bool fadeIn = !instant && !b.root.activeSelf;
            b.root.SetActive(true);
            b.text.text = text;
            b.shown = text;
            if (fadeIn)
            {
                b.text.alpha = 0f;
                b.running = StartCoroutine(FadeIn(b));
            }
            else b.text.alpha = 1f;
            return;
        }

        if (b.shown != text)
        {
            if (b.running != null) StopCoroutine(b.running);
            b.shown = text;
            b.running = StartCoroutine(Swap(b, text));
        }
    }

    IEnumerator FadeIn(Board b)
    {
        float t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            b.text.alpha = Mathf.Lerp(0f, 1f, t / 0.5f);
            yield return null;
        }
        b.text.alpha = 1f;
        b.running = null;
    }

    IEnumerator FadeOut(Board b)
    {
        float t = 0f;
        float startAlpha = b.text.alpha;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            b.text.alpha = Mathf.Lerp(startAlpha, 0f, t / 0.35f);
            yield return null;
        }
        b.root.SetActive(false);
        b.running = null;
    }

    IEnumerator Swap(Board b, string newText)
    {
        float t = 0f;
        float startAlpha = b.text.alpha;
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            b.text.alpha = Mathf.Lerp(startAlpha, 0f, t / 0.2f);
            yield return null;
        }
        b.text.text = newText;
        t = 0f;
        while (t < 0.4f)
        {
            t += Time.deltaTime;
            b.text.alpha = Mathf.Lerp(0f, 1f, t / 0.4f);
            yield return null;
        }
        b.text.alpha = 1f;
        b.running = null;
    }

    // top of the target object (its renderers), so the ember is never hidden inside it
    Vector3 TargetTop(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return t.position + Vector3.up * lightHeight;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return new Vector3(b.center.x, b.max.y + lightHeight, b.center.z);
    }

    void UpdateGuideLight()
    {
        if (guide == null) return;

        bool on = guideTarget != null;
        vis = Mathf.MoveTowards(vis, on ? 1f : 0f, Time.deltaTime * 3f);

        if (on)
        {
            Vector3 pos = TargetTop(guideTarget);
            pos.y += Mathf.Sin(Time.time * pulseSpeed * 0.7f) * 0.04f;
            if (!placed) { guide.transform.position = pos; placed = true; }
            else guide.transform.position = Vector3.Lerp(guide.transform.position, pos, Time.deltaTime * 6f);
        }
        else if (vis <= 0f) placed = false;

        float pulse = 0.55f + 0.45f * Mathf.Sin(Time.time * pulseSpeed);
        guide.range = lightRange;
        guide.color = lightColor;
        guide.intensity = lightIntensity * pulse * vis;

        if (orb != null)
        {
            bool visible = vis > 0.01f;
            if (orb.gameObject.activeSelf != visible) orb.gameObject.SetActive(visible);
            orb.localScale = Vector3.one * orbSize * vis * (0.85f + 0.15f * pulse);
            orb.localRotation = Quaternion.Euler(0f, Time.time * 70f, 0f);
            orbMaterial.SetColor("_EmissionColor", lightColor * (0.7f + 0.6f * pulse) * vis);
        }
    }
}