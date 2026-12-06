using System.Collections.Generic;
using UnityEngine;

// Highlights the interactive object the player is looking at (containers, paper, buttons, pads...).
// Add it to the Main Camera. It does not change any material asset:
// the object gets a soft warm tint through a MaterialPropertyBlock and a small "pop" in size.
// In the editor the object under the mouse is highlighted, on the phone the one in the centre of the view.
public class GazeHighlight : MonoBehaviour
{
    public float maxDistance = 60f;
    public bool ignoreGroundTeleport = true;   // do not highlight the floor you teleport on

    [Header("Look")]
    public Color highlightColor = new Color(1f, 0.78f, 0.45f);
    [Range(0f, 1f)] public float tintAmount = 0.25f;   // how much of the warm colour is added
    [Range(0f, 1f)] public float brighten = 0.25f;     // how much brighter the object gets
    [Range(0f, 0.3f)] public float popAmount = 0.06f;  // 0.06 = 6% bigger (0 = no size change)
    public float pulse = 0.15f;                        // gentle pulsing of the glow
    public float speed = 9f;                           // how fast the highlight fades in and out

    class State
    {
        public Transform t;
        public Vector3 baseScale;
        public Renderer[] rends;
        public Color[] baseColors;
        public bool[] hasColor;
        public bool animated;     // objects driven by an Animator are not scaled
        public float amount;
    }

    readonly List<State> states = new List<State>();
    MaterialPropertyBlock block;
    Camera cam;
    Transform hovered;

    void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        bool forcePop;
        hovered = FindTarget(out forcePop);
        if (hovered != null && Find(hovered) == null) states.Add(Create(hovered, forcePop));

        for (int i = states.Count - 1; i >= 0; i--)
        {
            State s = states[i];
            if (s.t == null) { states.RemoveAt(i); continue; }

            float goal = s.t == hovered ? 1f : 0f;
            s.amount = Mathf.MoveTowards(s.amount, goal, speed * Time.deltaTime);
            Apply(s);

            if (s.amount <= 0f && goal == 0f)
            {
                Clear(s);
                states.RemoveAt(i);
            }
        }
    }

    // returns the object to highlight (the interactive object itself, or the visual set in a HighlightProxy)
    Transform FindTarget(out bool forcePop)
    {
        forcePop = false;
        Ray ray;
#if UNITY_EDITOR
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null) ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        else
#endif
        ray = new Ray(cam.transform.position, cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance)) return null;
        var interactive = hit.collider.GetComponentInParent<Interactive>();
        if (interactive == null || !interactive.isActiveAndEnabled) return null;
        if (ignoreGroundTeleport && interactive.GetType().Name == "TeleportOnGround") return null;

        var proxy = interactive.GetComponent<HighlightProxy>();
        if (proxy != null)
        {
            if (proxy.ignore) return null;
            if (proxy.visual != null)
            {
                forcePop = true;
                return proxy.visual;
            }
        }
        return interactive.transform;
    }

    State Find(Transform t)
    {
        foreach (var s in states) if (s.t == t) return s;
        return null;
    }

    State Create(Transform t, bool forcePop)
    {
        var s = new State { t = t, baseScale = t.localScale };
        s.animated = !forcePop && t.GetComponentInParent<Animator>() != null;

        var all = t.GetComponentsInChildren<Renderer>();
        var list = new List<Renderer>();
        foreach (var r in all)
            if (r is MeshRenderer || r is SkinnedMeshRenderer) list.Add(r);

        s.rends = list.ToArray();
        s.baseColors = new Color[s.rends.Length];
        s.hasColor = new bool[s.rends.Length];
        for (int i = 0; i < s.rends.Length; i++)
        {
            Material m = s.rends[i].sharedMaterial;
            if (m != null && m.HasProperty("_Color"))
            {
                s.hasColor[i] = true;
                s.baseColors[i] = m.color;
            }
        }
        return s;
    }

    void Apply(State s)
    {
        float glow = s.amount * (1f + pulse * Mathf.Sin(Time.time * 5f));

        for (int i = 0; i < s.rends.Length; i++)
        {
            if (!s.hasColor[i] || s.rends[i] == null) continue;
            Color b = s.baseColors[i];
            Color c = b * (1f + brighten * glow) + highlightColor * (tintAmount * glow);
            c.a = b.a;
            s.rends[i].GetPropertyBlock(block);
            block.SetColor("_Color", c);
            s.rends[i].SetPropertyBlock(block);
        }

        if (!s.animated && popAmount > 0f)
            s.t.localScale = s.baseScale * (1f + popAmount * s.amount);
    }

    void Clear(State s)
    {
        foreach (var r in s.rends)
            if (r != null) r.SetPropertyBlock(null);
        if (!s.animated && s.t != null) s.t.localScale = s.baseScale;
    }

    void OnDisable()
    {
        foreach (var s in states)
            if (s.t != null) Clear(s);
        states.Clear();
    }
}