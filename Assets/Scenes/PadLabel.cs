using UnityEngine;

// Floating label above a pad. Add it to the pad object, type the text in the Inspector.
// The label always turns towards the player, bobs gently and fades out with distance.
// Uses the built-in TextMesh, so no extra package is needed.
public class PadLabel : MonoBehaviour
{
    [Header("Text")]
    public string text = "Launch site";
    [Tooltip("Shown instead of the text when the language is Finnish. Leave empty to keep the English text.")]
    public string finnishText = "";
    public Color color = new Color(1f, 0.92f, 0.75f, 1f);
    public int fontSize = 64;
    public float characterSize = 0.02f;   // makes the letters bigger or smaller

    [Header("Position")]
    public float height = 0.8f;           // metres above the pad
    public float bobAmount = 0.03f;
    public float bobSpeed = 1.5f;

    [Header("Fade with distance")]
    public float fadeStart = 8f;          // fully visible closer than this
    public float fadeEnd = 14f;           // invisible farther than this

    Transform label;
    TextMesh mesh;
    MeshRenderer meshRenderer;
    Camera cam;
    bool lastFinnish;

    void Awake()
    {
        var go = new GameObject("Label_" + text);
        label = go.transform;
        label.SetParent(transform, false);

        // cancel the pad's scale so the text is not stretched
        Vector3 s = transform.lossyScale;
        label.localScale = new Vector3(
            1f / Mathf.Max(0.0001f, Mathf.Abs(s.x)),
            1f / Mathf.Max(0.0001f, Mathf.Abs(s.y)),
            1f / Mathf.Max(0.0001f, Mathf.Abs(s.z)));

        mesh = go.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        mesh.font = font;
        mesh.text = text;
        mesh.fontSize = fontSize;
        mesh.characterSize = characterSize;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;

        meshRenderer = go.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = font.material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        label.position = transform.position + Vector3.up * height;
    }

    void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || label == null) return;

        bool finnish = Loc.IsFinnish;
        if (finnish != lastFinnish)
        {
            lastFinnish = finnish;
            mesh.text = finnish && !string.IsNullOrEmpty(finnishText) ? finnishText : text;
        }

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        label.position = transform.position + Vector3.up * (height + bob);

        // TextMesh is readable from its back side, so look away from the camera
        Vector3 away = label.position - cam.transform.position;
        if (away.sqrMagnitude > 0.0001f)
            label.rotation = Quaternion.LookRotation(away, Vector3.up);

        float dist = Vector3.Distance(cam.transform.position, transform.position);
        float alpha = Mathf.Clamp01(Mathf.InverseLerp(fadeEnd, fadeStart, dist));
        Color c = color;
        c.a = color.a * alpha;
        mesh.color = c;
        meshRenderer.enabled = alpha > 0.01f;
    }
}