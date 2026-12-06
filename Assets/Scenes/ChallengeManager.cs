using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Challenge mode in the Fireworks scene: a task appears on a board ("Make a RED firework."),
// the player builds and launches the rocket, and the game checks what was launched.
// Correct: a short chemistry explanation, then the next task. Wrong: a hint and another try.
//
// Setup: put this on an empty object, assign Assembly, Board Text (and optionally Board Root).
// The default tasks are created when you add the component (or: right-click the component > Reset).
// Texts can be translated through LocalizationManager (right-click this component >
// "Add challenge texts to LocalizationManager" fills in English + Finnish drafts).
public class ChallengeManager : MonoBehaviour
{
    [Serializable]
    public class Challenge
    {
        [TextArea(1, 3)] public string task;          // shown on the board
        [TextArea(1, 3)] public string explanation;   // shown after a correct answer
        [Tooltip("Colour names exactly as in the containers: red, orange, yellow, green, blue, violet, pink. All of them, and no others, must be in the rocket.")]
        public string[] colors = new string[] { "red" };
        [Header("Required effects")]
        public bool charcoal;
        public bool strobe;
        public bool sparks;
        [Tooltip("Off: the rocket may have extra effects. On: it must have exactly the effects ticked above.")]
        public bool exactEffects;
    }

    [Header("References")]
    public RocketAssembly assembly;
    public GameObject boardRoot;       // optional: the whole board
    public TMP_Text boardText;         // text on the board

    [Header("Second board (optional)")]
    [Tooltip("The verdict comes while the player watches the show from the launch site, so a copy of the board there is very useful. Both boards show the same text.")]
    public GameObject mirrorRoot;
    public TMP_Text mirrorText;

    [Header("Mode")]
    [Tooltip("Off: the challenges start when the player presses the Challenge button (ChallengeButton). On: they start at once.")]
    public bool startOnPlay = false;

    [Header("Challenges")]
    public List<Challenge> challenges = new List<Challenge>();

    [Header("Timing")]
    public float startDelay = 2f;          // pause before the first task
    public float feedbackDelay = 6f;       // time to watch the explosion before the verdict
    public float resultSeconds = 8f;       // how long the verdict stays on the board
    public int maxAttempts = 2;            // tries per task; after the last one the answer is shown

    [Header("Look")]
    public Color taskColor = new Color(1f, 0.95f, 0.8f);
    public Color successColor = new Color(0.55f, 1f, 0.55f);
    public Color failColor = new Color(1f, 0.6f, 0.45f);

    [Header("Sounds (optional)")]
    public AudioClip successSound;
    public AudioClip failSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    public int Solved { get; private set; }
    public int CurrentIndex { get; private set; }
    public bool Finished { get; private set; }
    public bool Running { get; private set; }

    Func<string> provider;
    float refreshTimer;
    bool waiting;
    List<RocketAssembly.LoadedRocket> launched;
    AudioSource audioSource;
    Coroutine runner;

    // ---------------------------------------------------------------- texts and translations

    string TaskKey(int i) { return "Challenge_" + (i + 1) + "_Task"; }
    string ExplainKey(int i) { return "Challenge_" + (i + 1) + "_Explain"; }

    string TaskText(int i)
    {
        return Loc.Tr("Challenge_Task", "Task") + " " + (i + 1) + " / " + challenges.Count + "\n"
             + Loc.Tr(TaskKey(i), challenges[i].task);
    }

    string Explain(int i) { return Loc.Tr(ExplainKey(i), challenges[i].explanation); }

    static string Describe(RocketAssembly.LoadedRocket r)
    {
        var parts = new List<string>();
        if (r.colors != null) foreach (var c in r.colors) parts.Add(Loc.Tr("Color_" + c, c));
        if (r.charcoal) parts.Add(Loc.Tr("Effect_charcoal", "golden curtain"));
        if (r.strobe) parts.Add(Loc.Tr("Effect_strobe", "strobe"));
        if (r.sparks) parts.Add(Loc.Tr("Effect_sparks", "sparks"));
        return parts.Count == 0 ? "-" : string.Join(" + ", parts);
    }

    static string DescribeFirst(List<RocketAssembly.LoadedRocket> rockets)
    {
        if (rockets == null || rockets.Count == 0) return "-";
        return Describe(rockets[0]) + (rockets.Count > 1 ? "  (+" + (rockets.Count - 1) + ")" : "");
    }

    static string DescribeAnswer(Challenge c)
    {
        return Describe(new RocketAssembly.LoadedRocket
        {
            colors = c.colors, charcoal = c.charcoal, strobe = c.strobe, sparks = c.sparks
        });
    }

    // ---------------------------------------------------------------- setup

    static Challenge Make(int n, string[] colors, bool charcoal, bool strobe, bool sparks)
    {
        return new Challenge
        {
            task = Loc.En("Challenge_" + n + "_Task"),
            explanation = Loc.En("Challenge_" + n + "_Explain"),
            colors = colors, charcoal = charcoal, strobe = strobe, sparks = sparks
        };
    }

    void Reset()
    {
        challenges = new List<Challenge>
        {
            Make(1, new[] { "red" },          false, false, false),
            Make(2, new[] { "green" },        false, false, false),
            Make(3, new[] { "blue" },         false, false, false),
            Make(4, new[] { "yellow" },       false, false, false),
            Make(5, new[] { "red" },          false, true,  false),
            Make(6, new[] { "red", "blue" },  false, false, false),
            Make(7, new[] { "orange" },       false, false, true),
        };
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void OnEnable()
    {
        if (assembly != null) assembly.RocketsLaunched += OnRocketsLaunched;
    }

    void OnDisable()
    {
        if (assembly != null) assembly.RocketsLaunched -= OnRocketsLaunched;
    }

    void Start()
    {
        if (assembly == null || boardText == null)
        {
            Debug.LogWarning("ChallengeManager needs Assembly and Board Text.", this);
            return;
        }
        if (challenges.Count == 0) Reset();
        if (startOnPlay) Begin(); else SetBoards(false);
    }

    // The Challenge button: starts the challenges, or stops them if they are running.
    public void Toggle()
    {
        if (Running) Stop(); else Begin();
    }

    // Starts the challenges from the first task.
    [ContextMenu("Restart challenges")]
    public void Begin()
    {
        if (assembly == null || boardText == null) return;
        if (challenges.Count == 0) Reset();
        if (runner != null) StopCoroutine(runner);
        Solved = 0; CurrentIndex = 0; Finished = false; waiting = false; launched = null;
        Running = true;
        runner = StartCoroutine(Run());
    }

    // Stops the challenges and hides the boards (back to free play).
    public void Stop()
    {
        if (runner != null) StopCoroutine(runner);
        runner = null;
        Running = false;
        waiting = false;
        provider = null;
        SetBoards(false);
    }

    void SetBoards(bool on)
    {
        if (boardRoot != null) boardRoot.SetActive(on);
        if (mirrorRoot != null) mirrorRoot.SetActive(on);
        if (!on)
        {
            if (boardText != null) boardText.text = "";
            if (mirrorText != null) mirrorText.text = "";
        }
    }

    void SetAllTexts(string s, bool recolor, Color color)
    {
        if (boardText != null)
        {
            if (recolor) boardText.color = color;
            if (boardText.text != s) boardText.text = s;
        }
        if (mirrorText != null)
        {
            if (recolor) mirrorText.color = color;
            if (mirrorText.text != s) mirrorText.text = s;
        }
    }

    [ContextMenu("Add challenge texts to LocalizationManager")]
    void FillTranslations()
    {
        Loc.FillInScene();
    }

    // ---------------------------------------------------------------- game flow

    void OnRocketsLaunched(List<RocketAssembly.LoadedRocket> rockets)
    {
        if (waiting) launched = rockets;
    }

    void Show(Func<string> textProvider, Color color)
    {
        provider = textProvider;
        SetBoards(true);
        SetAllTexts(textProvider(), true, color);
        refreshTimer = 0.3f;
    }

    // keeps the text up to date when the language is switched
    void Update()
    {
        if (provider == null) return;
        refreshTimer -= Time.unscaledDeltaTime;
        if (refreshTimer > 0f) return;
        refreshTimer = 0.3f;
        SetAllTexts(provider(), false, Color.white);
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(startDelay);
        int tries = Mathf.Max(1, maxAttempts);

        for (int i = 0; i < challenges.Count; i++)
        {
            CurrentIndex = i;
            int index = i;
            Challenge c = challenges[i];
            bool solved = false;

            for (int attempt = 1; attempt <= tries && !solved; attempt++)
            {
                Show(() => TaskText(index), taskColor);
                launched = null;
                waiting = true;
                yield return new WaitUntil(() => launched != null);
                waiting = false;
                var rockets = launched;

                Show(() => Loc.Tr("Challenge_Watch", "Watch the fireworks!"), taskColor);
                yield return new WaitForSeconds(feedbackDelay);

                solved = Matches(c, rockets);
                if (solved)
                {
                    Solved++;
                    Play(successSound);
                    Show(() => Loc.Tr("Challenge_Correct", "Correct!") + "\n" + Explain(index), successColor);
                }
                else
                {
                    Play(failSound);
                    bool last = attempt >= tries;
                    if (!last)
                        Show(() => Loc.Tr("Challenge_TryAgain", "Not quite.") + "\n"
                                 + Loc.Tr("Challenge_YouMade", "You made:") + " " + DescribeFirst(rockets), failColor);
                    else
                        Show(() => Loc.Tr("Challenge_Answer", "The answer:") + " " + DescribeAnswer(c) + "\n"
                                 + Explain(index), failColor);
                }
                yield return new WaitForSeconds(resultSeconds);
            }
        }

        Finished = true;
        Running = false;
        Show(() => Loc.Tr("Challenge_Done", "All tasks finished!") + "\n"
                 + Loc.Tr("Challenge_Solved", "Solved:") + " " + Solved + " / " + challenges.Count, successColor);
    }

    static bool Matches(Challenge c, List<RocketAssembly.LoadedRocket> rockets)
    {
        if (rockets == null) return false;
        foreach (var r in rockets) if (Matches(c, r)) return true;
        return false;
    }

    static bool Matches(Challenge c, RocketAssembly.LoadedRocket r)
    {
        var need = new HashSet<string>(c.colors ?? new string[0]);
        var have = new HashSet<string>(r.colors ?? new string[0]);
        if (!need.SetEquals(have)) return false;
        if (c.exactEffects) return r.charcoal == c.charcoal && r.strobe == c.strobe && r.sparks == c.sparks;
        return (!c.charcoal || r.charcoal) && (!c.strobe || r.strobe) && (!c.sparks || r.sparks);
    }

    void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip, soundVolume);
    }
}