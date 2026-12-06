using System.Collections.Generic;
using UnityEngine;

// Highlights the interactive object the player is looking at (containers, paper, buttons, pads...).
// Add it to the Main Camera. The colour shows the interaction mode:
//   Twist objects (containers, paper) glow gold, Press objects (buttons, pads) glow blue.
// The object gets a colour tint, a soft glow (emission) and a small "pop" in size.
// While highlighted, the object uses its own copy of the material; the original material is restored afterwards.
// In the editor the object under the mouse is highlighted, on the phone the one in the centre of the view.
public class GazeHighlight : MonoBehaviour
{
    public float maxDistance = 60f;
    public bool ignoreGroundTeleport = true;   // do not highlight the floor you teleport on

    [Header("Colours by interaction mode")]
    [Tooltip("Objects used with the Twist gesture (containers, paper)")]
    public Color twistColor = new Color(1f, 0.78f, 0.4f);      // warm gold
    [Tooltip("Objects used with Press (buttons, pads)")]
    public Color pressColor = new Color(0.45f, 0.8f, 1f);      // cool blue
    [Tooltip("Dwell objects")]
    public Color otherColor = new Color(0.6f, 1f, 0.6f);
    [Tooltip("Mode used when an object has no override (the camera's default interaction mode)")]
    public InteractMode defaultMode = InteractMode.Twist;

    [Header("Look")]
    [Range(0f, 1f)] public float tintAmount = 0.45f;   // how far the colour moves towards the highlight colour
    [Range(0f, 1f)] public float brighten = 0.25f;     // how much brighter the object gets
    [Range(0f, 3f)] public float glow = 0.9f;          // strength of the glow (emission)
    [Range(0f, 0.3f)] public float popAmount = 0.08f;  // 0.08 = 8% bigger (0 = no size change)
    public float pulse = 0.15f;                        // gentle pulsing of the glow
    public float speed = 9f;                           // how fast the highlight fades in and out

    class State
    {
        public Transform t;
        public Vector3 baseScale;
        public Renderer[] rends;
        public Material[][] original;   // the shared materials to give back
        public Material[][] copies;     // the copies used while highlighted
        public Color[][] baseColors;
        public bool[][] hasColor;
        public bool[][] hasEmission;
        public Color color;
        public float amount;
    }

    readonly List<State> states = new List<State>();
    Camera cam;
    Transform hovered;

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        bool forcePop;
        Color tint;
        hovered = FindTarget(out forcePop, out tint);
        if (hovered != null && Find(hovered) == null) states.Add(Create(hovered, tint));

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

    Transform FindTarget(out bool forcePop, out Color tint)
    {
        forcePop = false;
        tint = twistColor;
        Ray ray;
#if UNITY_EDITOR
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null) ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        else
#endif
        ray = new Ray(cam.transform.position, cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance)) return null;
        // same rule as CameraInteract: the Interactive script is on the object that was hit
        var interactive = hit.transform.GetComponent<Interactive>();
        if (interactive == null || !interactive.isActiveAndEnabled) return null;

        InteractMode mode = interactive.interactModeOverride;
        if (mode == InteractMode.None) mode = defaultMode;
        if (mode == InteractMode.Press || mode == InteractMode.Hold) tint = pressColor;
        else if (mode == InteractMode.Twist) tint = twistColor;
        else tint = otherColor;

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

    State Create(Transform t, Color tint)
    {
        var s = new State { t = t, baseScale = t.localScale, color = tint };

        var list = new List<Renderer>();
        foreach (var r in t.GetComponentsInChildren<Renderer>())
            if (r is MeshRenderer || r is SkinnedMeshRenderer) list.Add(r);

        int n = list.Count;
        s.rends = list.ToArray();
        s.original = new Material[n][];
        s.copies = new Material[n][];
        s.baseColors = new Color[n][];
        s.hasColor = new bool[n][];
        s.hasEmission = new bool[n][];

        for (int i = 0; i < n; i++)
        {
            Renderer r = s.rends[i];
            s.original[i] = r.sharedMaterials;
            s.copies[i] = r.materials;   // creates copies for this renderer only
            int m = s.copies[i].Length;
            s.baseColors[i] = new Color[m];
            s.hasColor[i] = new bool[m];
            s.hasEmission[i] = new bool[m];
            for (int j = 0; j < m; j++)
            {
                Material mat = s.copies[i][j];
                if (mat == null) continue;
                if (mat.HasProperty("_Color"))
                {
                    s.hasColor[i][j] = true;
                    s.baseColors[i][j] = mat.color;
                }
                if (mat.HasProperty("_EmissionColor"))
                {
                    s.hasEmission[i][j] = true;
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
            }
        }
        return s;
    }

    void Apply(State s)
    {
        float g = s.amount * (1f + pulse * Mathf.Sin(Time.time * 5f));

        for (int i = 0; i < s.rends.Length; i++)
        {
            for (int j = 0; j < s.copies[i].Length; j++)
            {
                Material mat = s.copies[i][j];
                if (mat == null) continue;
                if (s.hasColor[i][j])
                {
                    Color b = s.baseColors[i][j];
                    Color lit = b * (1f + brighten * g);
                    Color c = Color.Lerp(lit, s.color, tintAmount * g);
                    c.a = b.a;
                    mat.color = c;
                }
                if (s.hasEmission[i][j])
                    mat.SetColor("_EmissionColor", s.color * (glow * g));
            }
        }

        if (popAmount > 0f)
            s.t.localScale = s.baseScale * (1f + popAmount * s.amount);
    }

    void Clear(State s)
    {
        for (int i = 0; i < s.rends.Length; i++)
        {
            if (s.rends[i] != null) s.rends[i].sharedMaterials = s.original[i];
            foreach (var m in s.copies[i]) if (m != null) Destroy(m);
        }
        if (s.t != null) s.t.localScale = s.baseScale;
    }

    void OnDisable()
    {
        foreach (var s in states) Clear(s);
        states.Clear();
    }
}