using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Small helper for texts that can be shown in English or Finnish.
// It uses LocalizationManager (the key + english + finnish list in the scene).
//
//  - English mode: the text typed in the Inspector is shown (so your own wording always wins).
//  - Finnish mode: the Finnish text of the key is shown; if the key is missing, the English text is shown.
//
// The table below is the master list of keys. Right-click ChallengeManager or HintManager in the Inspector
// and choose "Add texts to LocalizationManager" to copy all missing keys (with Finnish drafts) into the scene.
public static class Loc
{
    // Special key: its Finnish text is "fi" and the English one "en". It tells us which language is on.
    public const string Probe = "Lang_Code";

    static int cachedFrame = -1;
    static bool cachedFinnish;

    public static bool IsFinnish
    {
        get
        {
            if (Time.frameCount == cachedFrame) return cachedFinnish;
            cachedFrame = Time.frameCount;
            var lm = LocalizationManager.Instance;
            cachedFinnish = lm != null && lm.GetTranslation(Probe) == "fi";
            return cachedFinnish;
        }
    }

    // The text for a key: the English text in English mode, the translation in Finnish mode.
    public static string Tr(string key, string english)
    {
        if (!IsFinnish) return english;
        var lm = LocalizationManager.Instance;
        string t = lm != null ? lm.GetTranslation(key) : null;
        if (!string.IsNullOrEmpty(t) && t != key) return t;

        // the key is not in the LocalizationManager (yet): use the built-in Finnish draft from the table below
        string builtIn = Fi(key);
        return builtIn != null ? builtIn : english;
    }

    // The Finnish draft of a key from the table (the key is matched without caring about capital letters). Null if unknown.
    public static string Fi(string key)
    {
        foreach (var row in Table)
            if (string.Equals(row[0], key, System.StringComparison.OrdinalIgnoreCase)) return row[2];
        return null;
    }

    // The default English text of a key from the table.
    public static string En(string key)
    {
        foreach (var row in Table) if (row[0] == key) return row[1];
        return key;
    }

    // key, English, Finnish (drafts - please check the Finnish)
    public static readonly string[][] Table =
    {
        new[] { Probe, "en", "fi" },

        // ---- hint boards (HintManager) ----
        new[] { "Hint_Welcome",    "Welcome to the Fireworks Workshop!\nIn real life this is dangerous.\nHere you can try it safely.", "Tervetuloa ilotulitetyöpajaan!\nTosielämässä tämä on vaarallista.\nTäällä voit kokeilla turvallisesti." },
        new[] { "Hint_Controls",   "Look at an object and press the button\nto use it",   "Katso esinettä ja paina painiketta\nkäyttääksesi sitä" },
        new[] { "Hint_Info",       "Gold glow = twist (tilt head)\nBlue glow = press the button", "Kultainen hohto = kallista päätä\nSininen hohto = paina painiketta" },
        new[] { "Hint_Pick",       "Choose up to 3 salts\n(you can add an effect too)",   "Valitse enintään 3 suolaa\n(voit lisätä myös tehosteen)" },
        new[] { "Hint_Roll",       "Click the paper to roll the rocket",                  "Kallista päätäsi paperin kohdalla,\njotta raketti rullautuu" },
        new[] { "Hint_Transport",  "Press TRANSPORT to carry\nthe rockets to the launch site", "Paina MOVE-painiketta viedäksesi\nraketit laukaisupaikalle" },
        new[] { "Hint_Carrying",   "Carrying the rockets...",                             "Raketteja viedään..." },
        new[] { "Hint_GoToPad",    "Move at least 10 m away\nfrom the launch site",       "Mene vähintään 10 metrin päähän\nlaukaisupaikasta" },
        new[] { "Hint_PressLaunch","Press LAUNCH",                                        "Paina LAUNCH-painiketta" },
        new[] { "Hint_Launching",  "Enjoy the show!",                                     "Nauti esityksestä!" },
        new[] { "Hint_PadTip",     "Look down and step on a pad\nto watch from another place", "Katso alas ja astu laatalle\nkatsoaksesi toisesta paikasta" },

        // ---- challenges (ChallengeManager) ----
        new[] { "Challenge_1_Task",    "Make a RED firework.",                         "Tee PUNAINEN ilotulite." },
        new[] { "Challenge_1_Explain", "Strontium (Sr) burns red.",                    "Strontium (Sr) palaa punaisena." },
        new[] { "Challenge_2_Task",    "Make a GREEN firework.",                       "Tee VIHREÄ ilotulite." },
        new[] { "Challenge_2_Explain", "Barium (Ba) burns green.",                     "Barium (Ba) palaa vihreänä." },
        new[] { "Challenge_3_Task",    "Make a BLUE firework.",                        "Tee SININEN ilotulite." },
        new[] { "Challenge_3_Explain", "Copper (Cu) burns blue. It is the hardest colour to make.", "Kupari (Cu) palaa sinisenä. Se on vaikein väri tehdä." },
        new[] { "Challenge_4_Task",    "Make a YELLOW firework.",                      "Tee KELTAINEN ilotulite." },
        new[] { "Challenge_4_Explain", "Sodium (Na) burns yellow.",                    "Natrium (Na) palaa keltaisena." },
        new[] { "Challenge_5_Task",    "Make a RED firework with a STROBE effect.",    "Tee PUNAINEN ilotulite STROBO-tehosteella." },
        new[] { "Challenge_5_Explain", "Magnesium and aluminium burn very bright and flash: that is the strobe effect.", "Magnesium ja alumiini palavat erittäin kirkkaasti ja välkkyvät: se on strobo-tehoste." },
        new[] { "Challenge_6_Task",    "Mix two colours: RED and BLUE.",               "Sekoita kaksi väriä: PUNAINEN ja SININEN." },
        new[] { "Challenge_6_Explain", "Purple comes from mixing red (strontium) and blue (copper).", "Violetti syntyy sekoittamalla punaista (strontium) ja sinistä (kupari)." },
        new[] { "Challenge_7_Task",    "Make an ORANGE firework with SPARKS.",         "Tee ORANSSI ilotulite KIPINÖILLÄ." },
        new[] { "Challenge_7_Explain", "Titanium makes bright white sparks.",          "Titaani tekee kirkkaita valkoisia kipinöitä." },

        new[] { "Challenge_Task",      "Task",                                         "Tehtävä" },
        new[] { "Challenge_Watch",     "Watch the fireworks!",                         "Katso ilotulitusta!" },
        new[] { "Challenge_Correct",   "Correct!",                                     "Oikein!" },
        new[] { "Challenge_TryAgain",  "Not quite.",                                   "Ei aivan." },
        new[] { "Challenge_YouMade",   "You made:",                                    "Teit:" },
        new[] { "Challenge_Answer",    "The answer:",                                  "Vastaus:" },
        new[] { "Challenge_Done",      "All tasks finished!",                          "Kaikki tehtävät tehty!" },
        new[] { "Challenge_Solved",    "Solved:",                                      "Ratkaistu:" },

        // ---- element cards (HintManager): symbol and name, colour, a fact ----
        new[] { "Element_Sr",   "Sr - Strontium\nBurns red.\nAlso used in emergency flares.",              "Sr - Strontium\nPalaa punaisena.\nKäytetään myös hätäraketeissa." },
        new[] { "Element_Ca",   "Ca - Calcium\nBurns orange.\nAlso in your bones and milk.",               "Ca - Kalsium\nPalaa oranssina.\nLöytyy myös luista ja maidosta." },
        new[] { "Element_Na",   "Na - Sodium\nBurns yellow.\nAlso in table salt.",                         "Na - Natrium\nPalaa keltaisena.\nLöytyy myös ruokasuolasta." },
        new[] { "Element_Ba",   "Ba - Barium\nBurns green.\nIts salts are poisonous.",                     "Ba - Barium\nPalaa vihreänä.\nSen suolat ovat myrkyllisiä." },
        new[] { "Element_Cu",   "Cu - Copper\nBurns blue.\nThe hardest colour to make.",                   "Cu - Kupari\nPalaa sinisenä.\nVaikein väri tehdä." },
        new[] { "Element_K",    "K - Potassium\nBurns violet.\nAlso in bananas.",                          "K - Kalium\nPalaa violettina.\nLöytyy myös banaaneista." },
        new[] { "Element_Li",   "Li - Lithium\nBurns pink.\nAlso used in batteries.",                      "Li - Litium\nPalaa vaaleanpunaisena.\nKäytetään myös akuissa." },
        new[] { "Element_MgAl", "Mg + Al: strobe\nMagnesium and aluminium\nburn bright and flash.",         "Mg + Al: strobo\nMagnesium ja alumiini\npalavat kirkkaasti ja välkkyvät." },
        new[] { "Element_C",    "C: golden curtain\nCharcoal sparks slowly\nand falls like golden rain.",  "C: kultainen verho\nHiili kipinöi hitaasti\nja putoaa kultasateena." },
        new[] { "Element_Ti",   "Ti - Titanium\nMakes bright white sparks.\nAlso used in aircraft.",       "Ti - Titaani\nTekee kirkkaita valkoisia kipinöitä.\nKäytetään myös lentokoneissa." },

        // ---- pad labels (PadLabel): key = "Pad_" + the English text of the label ----
        new[] { "Pad_Under",    "Under",    "Alla" },
        new[] { "Pad_Under the rocks",   "Under the rocks",   "Kivien alla" },
        new[] { "Pad_Under the rockets", "Under the rockets", "Rakettien alla" },
        new[] { "Pad_Close",    "Close",    "Lähellä" },
        new[] { "Pad_Mid",      "Mid",      "Keskellä" },
        new[] { "Pad_Far",      "Far",      "Kaukana" },
        new[] { "Pad_Workshop", "Workshop", "Työpaja" },

        new[] { "Color_red",    "red",    "punainen" },
        new[] { "Color_orange", "orange", "oranssi" },
        new[] { "Color_yellow", "yellow", "keltainen" },
        new[] { "Color_green",  "green",  "vihreä" },
        new[] { "Color_blue",   "blue",   "sininen" },
        new[] { "Color_violet", "violet", "violetti" },
        new[] { "Color_pink",   "pink",   "vaaleanpunainen" },

        new[] { "Effect_charcoal", "golden curtain", "kultainen verho" },
        new[] { "Effect_strobe",   "strobe",         "strobo" },
        new[] { "Effect_sparks",   "sparks",         "kipinät" },
    };

    // Adds every key that is not in the list yet. Returns how many were added.
    public static int AddMissing(LocalizationManager lm)
    {
        int added = 0;
        foreach (var row in Table)
        {
            bool exists = false;
            foreach (var t in lm.translations) if (t.key == row[0]) { exists = true; break; }
            if (exists) continue;
            lm.translations.Add(new LocalizationManager.Translation { key = row[0], english = row[1], finnish = row[2] });
            added++;
        }
        return added;
    }

    // Editor only: fills the LocalizationManager of the open scene.
    public static void FillInScene()
    {
#if UNITY_EDITOR
        var lm = Object.FindFirstObjectByType<LocalizationManager>();
        if (lm == null)
        {
            Debug.LogWarning("There is no LocalizationManager in this scene. Copy it from QuizScene first (Ctrl+C there, Ctrl+V here).");
            return;
        }
        Undo.RecordObject(lm, "Add texts to LocalizationManager");
        int added = AddMissing(lm);
        EditorUtility.SetDirty(lm);
        Debug.Log("Added " + added + " translations to LocalizationManager.");
#endif
    }
}