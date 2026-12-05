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

    [Header("Rack")]
    [FormerlySerializedAs("maksRakiet")] public int maxRockets = 8;
    [FormerlySerializedAs("gotoweRakiety")] public GameObject[] readyRockets;

    [Header("Messages (optional)")]
    [FormerlySerializedAs("komunikat")] public TMP_Text messageText;

    struct LoadedRocket { public string[] colors; public bool charcoal, strobe, sparks; }

    readonly List<LoadedRocket> queue = new List<LoadedRocket>();
    readonly List<string> selectedColors = new List<string>();   // colours chosen for the rocket that is being made
    readonly List<string> landedColors = new List<string>();     // colours whose powder is already on the paper
    readonly List<GameObject> segments = new List<GameObject>();
    bool rollingNow, launching;
    float clipLength = 2f;

    // data of the template strip
    bool layerReady;
    Transform layerParent;
    Vector3 layerLocalPosition, layerLocalScale;
    Quaternion layerLocalRotation;
    float layerLength = 1f;

    public bool IsRolling => rollingNow;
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
        if (rollingNow || launching) return;
        if (selectedColors.Count == 0) { ShowMessage("Choose a metal salt first"); return; }
        if (rollingBlocked) { ShowMessage("Wait, the powder is still pouring"); return; }
        if (queue.Count >= maxRockets) { ShowMessage("Rack is full - launch the rockets"); return; }
        StartCoroutine(RollCoroutine());
    }

    IEnumerator RollCoroutine()
    {
        rollingNow = true;
        foreach (var s in segments) if (s != null) s.SetActive(false);   // the powder disappears into the rolling paper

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

    public void Launch()
    {
        if (rollingNow || launching) return;
        if (queue.Count == 0) { ShowMessage("No rockets - roll the paper first"); return; }

        if (player != null && launcher != null)
        {
            Vector3 d = player.position - launcher.transform.position;
            d.y = 0;
            if (d.magnitude < minDistance)
            {
                ShowMessage("Too close! Teleport to a safe distance");
                return;
            }
        }
        StartCoroutine(LaunchCoroutine());
    }

    IEnumerator LaunchCoroutine()
    {
        launching = true;
        for (int t = Mathf.CeilToInt(fuseDelay); t > 0; t--)
        {
            ShowMessage("Launching in " + t + "...  choose a place to watch");
            yield return new WaitForSeconds(1f);
        }
        ShowMessage("");

        var copy = new List<LoadedRocket>(queue);
        queue.Clear();
        RefreshRack();

        foreach (var r in copy)
        {
            launcher.Launch(r.colors, r.charcoal, r.strobe, r.sparks);
            yield return new WaitForSeconds(delayBetweenRockets);
        }
        launching = false;
    }

    void RefreshRack()
    {
        if (readyRockets == null) return;
        for (int i = 0; i < readyRockets.Length; i++)
            if (readyRockets[i] != null) readyRockets[i].SetActive(i < queue.Count);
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

    IEnumerator GrowSegment(GameObject segment, float time)
    {
        if (segment == null) yield break;
        Vector3 full = segment.transform.localScale;
        float t = 0f;
        while (t < time && segment != null)
        {
            t += Time.deltaTime;
            segment.transform.localScale = Vector3.Lerp(full * 0.2f, full, t / time);
            yield return null;
        }
        if (segment != null) segment.transform.localScale = full;
    }
}