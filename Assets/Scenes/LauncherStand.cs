using UnityEngine;

// Builds a simple launcher under the rockets of the rack: one tube for every rocket slot and a base plank.
// Use: put this script on any object, drag RocketAssembly into "Assembly", then right-click the component
// title (or the three dots) and choose "Generate stand". Choose "Remove stand" to delete it again.
// If RocketAssembly has a Launch Site, the stand is built there (the same layout as the rack); otherwise under the rack.
// Run it while the Rocket_1...8 objects are active in the scene (not in Play mode).
public class LauncherStand : MonoBehaviour
{
    [Header("What to build around")]
    public RocketAssembly assembly;          // its "Ready Rockets" are the slots

    [Header("Look")]
    public Color color = new Color(0.22f, 0.2f, 0.19f);
    [Range(0.2f, 1f)] public float tubeHeightFraction = 0.45f;   // how much of the rocket the tube covers
    public float tubeRadiusScale = 1.4f;                         // tube radius compared with the rocket
    public bool addBase = true;
    public float baseMargin = 0.4f;
    public float baseThickness = 0.12f;

    [SerializeField, HideInInspector] GameObject generated;

    const string StandName = "Generated_LauncherStand";

    [ContextMenu("Generate stand")]
    public void Generate()
    {
        Remove();
        if (assembly == null || assembly.readyRockets == null || assembly.readyRockets.Length == 0)
        {
            Debug.LogWarning("LauncherStand: assign RocketAssembly with Ready Rockets first.");
            return;
        }

        generated = new GameObject(StandName);
        Material material = MakeMaterial();

        // if there is a launch site, the stand goes there
        Vector3 shift = Vector3.zero;
        if (assembly.launchSite != null && assembly.readyRockets[0] != null)
            shift = assembly.launchSite.position - assembly.readyRockets[0].transform.position;

        float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue, lowestY = float.MaxValue;

        foreach (var slotObject in assembly.readyRockets)
        {
            if (slotObject == null) continue;

            Bounds b;
            if (!TryGetBounds(slotObject.transform, out b))
                b = new Bounds(slotObject.transform.position + Vector3.up * 0.5f, new Vector3(0.4f, 1f, 0.4f));

            b.center += shift;
            float radius = Mathf.Max(b.extents.x, b.extents.z) * tubeRadiusScale;
            float height = b.size.y * tubeHeightFraction;
            float bottom = b.min.y;

            var tube = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tube.name = "Tube_" + slotObject.name;
            tube.transform.SetParent(generated.transform, true);
            tube.transform.position = new Vector3(b.center.x, bottom + height * 0.5f, b.center.z);
            tube.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);   // a Unity cylinder is 2 units high
            Finish(tube, material);

            minX = Mathf.Min(minX, b.center.x - radius); maxX = Mathf.Max(maxX, b.center.x + radius);
            minZ = Mathf.Min(minZ, b.center.z - radius); maxZ = Mathf.Max(maxZ, b.center.z + radius);
            lowestY = Mathf.Min(lowestY, bottom);
        }

        if (addBase && lowestY < float.MaxValue)
        {
            var plank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plank.name = "Base";
            plank.transform.SetParent(generated.transform, true);
            plank.transform.position = new Vector3((minX + maxX) * 0.5f, lowestY - baseThickness * 0.5f, (minZ + maxZ) * 0.5f);
            plank.transform.localScale = new Vector3(maxX - minX + baseMargin, baseThickness, maxZ - minZ + baseMargin);
            Finish(plank, material);
        }

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    [ContextMenu("Remove stand")]
    public void Remove()
    {
        if (generated != null) DestroyImmediate(generated);
        var leftover = GameObject.Find(StandName);
        while (leftover != null)
        {
            DestroyImmediate(leftover);
            leftover = GameObject.Find(StandName);
        }
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    Material MakeMaterial()
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var m = new Material(shader);
        m.color = color;
        return m;
    }

    static void Finish(GameObject go, Material material)
    {
        var collider = go.GetComponent<Collider>();
        if (collider != null) DestroyImmediate(collider);   // the gaze must not hit the launcher
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    static bool TryGetBounds(Transform t, out Bounds bounds)
    {
        bounds = new Bounds(t.position, Vector3.zero);
        bool any = false;
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
            if (!any) { bounds = r.bounds; any = true; }
            else bounds.Encapsulate(r.bounds);
        }
        return any && bounds.size.sqrMagnitude > 0.0001f;
    }
}