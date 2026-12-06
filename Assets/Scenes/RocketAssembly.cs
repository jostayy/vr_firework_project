using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class RocketAssembly : MonoBehaviour
{
    public enum ColorResult { Added, Removed, Refused }
    public enum SplitAxis { X, Y, Z }

    [Header("References")]
    [FormerlySerializedAs("wyrzutnia")] public FireworkController launcher;
    public Animator animator;
    [FormerlySerializedAs("nazwaStanu")] public string stateName = "roll";
    [FormerlySerializedAs("zwijanie")] public RocketRolling rolling;      // if set, it replaces the Animator
    [FormerlySerializedAs("pojemniki")] public ElementContainer[] containers;

    [Header("Mixing colours")]
    public int maxColors = 3;                       // how many salts can go into one rocket
    [Tooltip("The flat strip on the paper (PowderLayer). It is a template: it is split into one segment per colour.")]
    public GameObject powderLayer;
    [Tooltip("Along which axis of the strip the colours lie side by side. Try X, and if the segments look wrong, Z.")]
    public SplitAxis layerSplitAxis = SplitAxis.X;

    [Header("Safety and launching")]
    [FormerlySerializedAs("gracz")] public Transform player;
    [FormerlySerializedAs("minDystans")] public float minDistance = 10f;
    [FormerlySerializedAs("opoznienieLontu")] public float fuseDelay = 3f;
    [FormerlySerializedAs("odstepMiedzyRakietami")] public float delayBetweenRockets = 0.6f;

    [Header("Launch site (optional)")]
    [Tooltip("An empty object far from the workshop, in the safe launching zone. If set, the rockets from the rack are carried there (TRANSPORT button) and fired from there.")]
    public Transform launchSite;
    public float carryTime = 2.5f;

    [Header("Rack")]
    [FormerlySerializedAs("maksRakiet")] public int maxRockets = 8;
    [FormerlySerializedAs("gotoweRakiety")] public GameObject[] readyRockets;

    [Header("Messages (optional)")]
    [FormerlySerializedAs("komunikat")] public TMP_Text messageText;

    [Header("Sounds (optional)")]
    public AudioClip rollSound;        // the paper is rolled
    public AudioClip transportSound;   // the rockets are carried to the launch site
    public AudioClip tickSound;        // every second of the countdown
    [Range(0f, 1f)] public float soundVolume = 1f;

    public struct LoadedRocket { public string[] colors; public bool charcoal, strobe, sparks; }

    // Raised when the countdown ends and the rockets take off. ChallengeManager listens to it.
    public event System.Action<List<LoadedRocket>> RocketsLaunched;

    readonly List<LoadedRocket> queue = new List<LoadedRocket>();       // rockets on the rack at the workshop
    readonly List<LoadedRocket> siteQueue = new List<LoadedRocket>();   // rockets already carried to the launch site
    readonly List<GameObject> siteVisuals = new List<GameObject>();     // their models at the launch site
    readonly List<string> selectedColors = new List<string>();   // colours chosen for the rocket that is being made
    readonly List<string> landedColors = new List<string>();     // colours whose powder is already on the paper
    readonly List<GameObject> segments = new List<GameObject>();
    bool rollingNow, launching, carrying;
    AudioSource audioSource;
    float clipLength = 2f;

    // data of the template strip
    bool layerReady;
    Transform layerParent;
    Vector3 layerLocalPosition, layerLocalScale;
    Quaternion layerLocalRotation;
    float layerLength = 1f;

    public bool IsRolling => rollingNow;

    // read-only state, used by HintManager
    public int SelectedCount => selectedColors.Count;
    public int RackCount => queue.Count;
    public int SiteCount => siteQueue.Count;
    public bool IsLaunching => launching;
    public bool IsCarrying => carrying;
    public bool PlayerIsSafe
    {
        get
        {
            Transform site = launchSite != null ? launchSite : (launcher != null ? launcher.transform : null);
            if (player == null || site == null) return true;
            Vector3 d = player.position - site.position;
            d.y = 0;
            return d.magnitude >= minDistance;
        }
    }
    [HideInInspector] public bool rollingBlocked;

    void Awake()
    {
        if (containers == null || containers.Length == 0)
            containers = FindObjectsByType<ElementContainer>(FindObjectsSortMode.None);

        if (rolling == null && animator != null)
        {
            var clips = animator.runtimeAnimatorController.animationClips;
            foreach (var c in clips)
                if (c.name == stateName) clipLength = c.length;
            if (clips.Length > 0 && clipLength == 2f) clipLength = clips[0].length;

            animator.Play(stateName, 0, 0f);
            animator.Update(0f);
            animator.speed = 0f;
        }
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;   // 2D: always equally loud

        PrepareLayer();
        RefreshRack();
        ShowMessage("");
    }

    // Adds a colour to the rocket or takes it away again.
    public ColorResult ToggleColor(string color)
    {
        if (rollingNow || launching) return ColorResult.Refused;
        if (rollingBlocked) { ShowMessage("Wait, the powder is still pouring"); return ColorResult.Refused; }

        if (selectedColors.Contains(color))
        {
            selectedColors.Remove(color);
            landedColors.Remove(color);
            RebuildLayer(0f);
            return ColorResult.Removed;
        }
        if (selectedColors.Count >= maxColors)
        {
            ShowMessage("Up to " + maxColors + " colours - click a selected one to remove it");
            return ColorResult.Refused;
        }
        selectedColors.Add(color);
        return ColorResult.Added;
    }

    // Called by a container when its powder reaches the paper: a segment in that colour appears.
    public void PowderLanded(string color, float growTime)
    {
        if (!selectedColors.Contains(color) || landedColors.Contains(color)) return;
        landedColors.Add(color);
        RebuildLayer(growTime);
    }

    public void Roll()
    {
        if (rollingNow || launching || carrying) return;
        if (selectedColors.Count == 0) { ShowMessage("Choose a metal salt first"); return; }
        if (rollingBlocked) { ShowMessage("Wait, the powder is still pouring"); return; }
        if (queue.Count >= maxRockets) { ShowMessage(launchSite != null ? "Rack is full - transport the rockets to the launch site" : "Rack is full - launch the rockets"); return; }
        StartCoroutine(RollCoroutine());
    }

    IEnumerator RollCoroutine()
    {
        rollingNow = true;
        foreach (var s in segments) if (s != null) s.SetActive(false);   // the powder disappears into the rolling paper
        PlaySound(rollSound);

        if (rolling != null)
        {
            yield return StartCoroutine(rolling.Play());
        }
        else
        {
            animator.speed = 1f;
            animator.Play(stateName, 0, 0f);
            yield return new WaitForSeconds(clipLength);
        }

        queue.Add(new LoadedRocket
        {
            colors = selectedColors.ToArray(),
            charcoal = launcher.charcoalEffect,
            strobe = launcher.strobeEffect,
            sparks = launcher.sparksEffect
        });

        selectedColors.Clear();
        landedColors.Clear();
        RebuildLayer(0f);
        foreach (var c in containers) if (c != null) c.Clear();
        launcher.ClearEffects();   // the effects are used up by this rocket

        if (rolling == null)
        {
            animator.Play(stateName, 0, 0f);
            animator.Update(0f);
            animator.speed = 0f;
        }

        RefreshRack();
        ShowMessage("Rockets on the rack: " + queue.Count);
        rollingNow = false;
    }

    // TRANSPORT button: the rockets from the rack are carried to the safe launch site.
    public void Transport()
    {
        if (rollingNow || launching || carrying) return;
        if (launchSite == null) { ShowMessage("No launch site is set"); return; }
        if (queue.Count == 0) { ShowMessage("No rockets on the rack - roll the paper first"); return; }
        if (siteQueue.Count + queue.Count > maxRockets) { ShowMessage("The launch site is full - launch the rockets first"); return; }
        if (readyRockets == null || readyRockets.Length < queue.Count || readyRockets[0] == null) return;
        StartCoroutine(TransportCoroutine());
    }

    IEnumerator TransportCoroutine()
    {
        carrying = true;
        ShowMessage("Carrying the rockets to the launch site...");
        PlaySound(transportSound);

        int n = queue.Count;
        Vector3 rackOrigin = readyRockets[0].transform.position;
        var movers = new List<Transform>();
        var from = new List<Vector3>();
        var to = new List<Vector3>();

        for (int i = 0; i < n; i++)
        {
            GameObject rackRocket = readyRockets[i];
            // a copy of the rocket travels, the rack rocket disappears at once
            GameObject copy = Instantiate(rackRocket, rackRocket.transform.parent);
            copy.name = "SiteRocket";
            copy.SetActive(true);
            copy.transform.SetPositionAndRotation(rackRocket.transform.position, rackRocket.transform.rotation);

            int layoutSlot = Mathf.Min(siteQueue.Count + i, readyRockets.Length - 1);
            Vector3 offset = readyRockets[layoutSlot].transform.position - rackOrigin;

            movers.Add(copy.transform);
            from.Add(copy.transform.position);
            to.Add(launchSite.position + offset);
            siteVisuals.Add(copy);
        }
        siteQueue.AddRange(queue);
        queue.Clear();
        RefreshRack();

        float elapsed = 0f;
        while (elapsed < carryTime)
        {
            elapsed += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, elapsed / Mathf.Max(0.01f, carryTime));
            for (int i = 0; i < movers.Count; i++)
                if (movers[i] != null) movers[i].position = Vector3.Lerp(from[i], to[i], k);
            yield return null;
        }
        for (int i = 0; i < movers.Count; i++)
            if (movers[i] != null) movers[i].position = to[i];

        ShowMessage("Rockets at the launch site: " + siteQueue.Count);
        carrying = false;
    }

    public void Launch()
    {
        if (rollingNow || launching || carrying) return;

        bool fromSite = launchSite != null;
        int available = fromSite ? siteQueue.Count : queue.Count;
        if (available == 0)
        {
            ShowMessage(fromSite && queue.Count > 0 ? "Transport the rockets to the launch site first" : "No rockets - roll the paper first");
            return;
        }

        Transform site = fromSite ? launchSite : (launcher != null ? launcher.transform : null);
        if (player != null && site != null)
        {
            Vector3 d = player.position - site.position;
            d.y = 0;
            if (d.magnitude < minDistance)
            {
                ShowMessage("Too close! Teleport to a safe distance");
                return;
            }
        }
        StartCoroutine(LaunchCoroutine(fromSite));
    }

    IEnumerator LaunchCoroutine(bool fromSite)
    {
        launching = true;
        for (int t = Mathf.CeilToInt(fuseDelay); t > 0; t--)
        {
            ShowMessage("Launching in " + t + "...  choose a place to watch");
            PlaySound(tickSound);
            yield return new WaitForSeconds(1f);
        }
        ShowMessage("");

        // the rockets that will be fired, and the objects they take off from
        var fire = new List<LoadedRocket>(fromSite ? siteQueue : queue);
        var models = new List<GameObject>();
        if (fromSite)
        {
            models.AddRange(siteVisuals);
            siteQueue.Clear();
            siteVisuals.Clear();
        }
        else
        {
            for (int i = 0; i < fire.Count; i++)
                models.Add(readyRockets != null && i < readyRockets.Length ? readyRockets[i] : null);
            queue.Clear();
        }

        RocketsLaunched?.Invoke(new List<LoadedRocket>(fire));

        for (int i = 0; i < fire.Count; i++)
        {
            GameObject model = i < models.Count ? models[i] : null;
            Transform slot = model != null ? model.transform : null;
            var rocket = fire[i];
            launcher.Launch(rocket.colors, rocket.charcoal, rocket.strobe, rocket.sparks, slot);   // the rocket takes off from its place
            if (model != null)
            {
                if (fromSite) Destroy(model); else model.SetActive(false);
            }
            yield return new WaitForSeconds(delayBetweenRockets);
        }

        RefreshRack();
        launching = false;
    }

    void RefreshRack()
    {
        if (readyRockets == null) return;
        for (int i = 0; i < readyRockets.Length; i++)
            if (readyRockets[i] != null) readyRockets[i].SetActive(i < queue.Count);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip, soundVolume);
    }

    void ShowMessage(string text)
    {
        if (messageText != null) messageText.text = text;
        if (!string.IsNullOrEmpty(text)) Debug.Log(text);
    }

    // ---- powder on the paper: one segment per colour ----

    float AxisValue(Vector3 v)
    {
        return layerSplitAxis == SplitAxis.X ? v.x : layerSplitAxis == SplitAxis.Y ? v.y : v.z;
    }

    Vector3 AxisVector(float value)
    {
        return layerSplitAxis == SplitAxis.X ? new Vector3(value, 0f, 0f)
             : layerSplitAxis == SplitAxis.Y ? new Vector3(0f, value, 0f)
             : new Vector3(0f, 0f, value);
    }

    Vector3 DivideAlongAxis(Vector3 v, float divisor)
    {
        if (layerSplitAxis == SplitAxis.X) v.x /= divisor;
        else if (layerSplitAxis == SplitAxis.Y) v.y /= divisor;
        else v.z /= divisor;
        return v;
    }

    void PrepareLayer()
    {
        if (powderLayer == null || layerReady) return;
        Transform t = powderLayer.transform;
        layerParent = t.parent;
        layerLocalPosition = t.localPosition;
        layerLocalRotation = t.localRotation;
        layerLocalScale = t.localScale;
        if (layerLocalScale.sqrMagnitude <= 0f) layerLocalScale = Vector3.one;

        float meshLength = 1f;
        var filter = powderLayer.GetComponent<MeshFilter>();
        if (filter != null && filter.sharedMesh != null)
        {
            meshLength = AxisValue(filter.sharedMesh.bounds.size);
            if (meshLength < 0.0001f) meshLength = 1f;
        }
        layerLength = meshLength * AxisValue(layerLocalScale);

        powderLayer.SetActive(false);   // the original is only a template
        layerReady = true;
    }

    void RebuildLayer(float growTime)
    {
        if (powderLayer == null) return;
        PrepareLayer();

        foreach (var s in segments) if (s != null) Destroy(s);
        segments.Clear();

        int n = landedColors.Count;
        for (int i = 0; i < n; i++)
        {
            GameObject segment = Instantiate(powderLayer, layerParent);
            segment.name = "PowderSegment_" + landedColors[i];
            Transform st = segment.transform;
            st.localRotation = layerLocalRotation;
            float offset = ((i + 0.5f) / n - 0.5f) * layerLength;
            st.localPosition = layerLocalPosition + layerLocalRotation * AxisVector(offset);
            st.localScale = DivideAlongAxis(layerLocalScale, n);

            var r = segment.GetComponent<Renderer>();
            if (r != null) r.material.color = ElementColors.FromName(landedColors[i]);
            segment.SetActive(true);
            segments.Add(segment);
        }

        if (growTime > 0f && n > 0) StartCoroutine(GrowSegment(segments[n - 1], growTime));
    }

    // the powder settles: it grows with an ease-out, swells slightly and darkens from a lighter, "falling" tint
    IEnumerator GrowSegment(GameObject segment, float time)
    {
        if (segment == null) yield break;
        Vector3 full = segment.transform.localScale;
        var rend = segment.GetComponent<Renderer>();
        Color finalColor = rend != null ? rend.material.color : Color.white;
        Color freshColor = Color.Lerp(finalColor, Color.white, 0.45f);
        float t = 0f;
        while (t < time && segment != null)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / time);
            float ease = 1f - Mathf.Pow(1f - k, 3f);
            float swell = 1f + 0.06f * Mathf.Sin(k * Mathf.PI);
            segment.transform.localScale = full * (Mathf.Lerp(0.15f, 1f, ease) * swell);
            if (rend != null) rend.material.color = Color.Lerp(freshColor, finalColor, ease);
            yield return null;
        }
        if (segment != null)
        {
            segment.transform.localScale = full;
            if (rend != null) rend.material.color = finalColor;
        }
    }
}