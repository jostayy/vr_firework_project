using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class ElementContainer : Interactive
{
    [FormerlySerializedAs("skladanie")] public RocketAssembly assembly;
    [FormerlySerializedAs("kolor")] public string color = "blue";

    [Header("Pouring effect (optional)")]
    [FormerlySerializedAs("podswietlenie")] public GameObject ball;          // the ball above the container
    [FormerlySerializedAs("proszek")] public ParticleSystem powder;          // shared powder stream
    [FormerlySerializedAs("punktSypania")] public Transform pourPoint;       // point above the paper where the ball pours
    [FormerlySerializedAs("warstwaProszku")] public GameObject powderLayer;  // flat object on the paper (no collider)
    [FormerlySerializedAs("czasLotu")] public float flightTime = 0.6f;
    [FormerlySerializedAs("czasSypania")] public float pourTime = 1.5f;

    Vector3 homePosition;
    Vector3 layerScale = Vector3.one;
    bool selected;

    void Awake()
    {
        if (ball != null) homePosition = ball.transform.position;
        if (powderLayer != null && powderLayer.transform.localScale.sqrMagnitude > 0f)
            layerScale = powderLayer.transform.localScale;
        Hide();
        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public new void Interact()
    {
        if (assembly == null) return;
        bool isSelected = assembly.ToggleColor(color);
        if (isSelected)
        {
            selected = true;
            StopAllCoroutines();
            StartCoroutine(Sequence());
        }
        else
        {
            Clear();
        }
    }

    // called by RocketAssembly after rolling and when the colour changes
    public void Clear()
    {
        StopAllCoroutines();
        selected = false;
        Hide();
        if (assembly != null) assembly.rollingBlocked = false;
    }

    IEnumerator Sequence()
    {
        Color c = ColorFromName(color);
        assembly.rollingBlocked = true;

        Transform ballTransform = ball != null ? ball.transform : null;
        Vector3 target = pourPoint != null ? pourPoint.position
                       : (ballTransform != null ? ballTransform.position : transform.position);

        if (ballTransform != null)
        {
            ballTransform.position = homePosition;
            ball.SetActive(true);
            var r = ball.GetComponentInChildren<Renderer>();
            if (r != null) r.material.color = c;

            float t = 0f;
            while (t < flightTime)
            {
                t += Time.deltaTime;
                ballTransform.position = Vector3.Lerp(homePosition, target, Mathf.SmoothStep(0f, 1f, t / flightTime));
                yield return null;
            }
            ballTransform.position = target;
        }

        if (powder != null)
        {
            powder.transform.position = target;
            var main = powder.main;
            main.startColor = c;
            main.loop = true;
            powder.Clear();
            powder.Play();
        }

        if (powderLayer != null)
        {
            powderLayer.SetActive(true);
            var layerRenderer = powderLayer.GetComponent<Renderer>();
            if (layerRenderer != null) layerRenderer.material.color = c;
        }

        float s = 0f;
        while (s < pourTime)
        {
            s += Time.deltaTime;
            if (powderLayer != null)
                powderLayer.transform.localScale =
                    Vector3.Lerp(layerScale * 0.2f, layerScale, s / pourTime);
            yield return null;
        }

        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (ballTransform != null)
        {
            ball.SetActive(false);
            ballTransform.position = homePosition;
        }
        assembly.rollingBlocked = false;
    }

    void Hide()
    {
        if (ball != null)
        {
            ball.SetActive(false);
            ball.transform.position = homePosition;
        }
        if (powderLayer != null) powderLayer.SetActive(false);
        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    static Color ColorFromName(string name)
    {
        switch (name)
        {
            case "red": return new Color(1f, 0.15f, 0.1f);
            case "orange": return new Color(1f, 0.5f, 0.1f);
            case "yellow": return new Color(1f, 0.9f, 0.2f);
            case "green": return new Color(0.2f, 1f, 0.3f);
            case "blue": return new Color(0.25f, 0.5f, 1f);
            default: return Color.white;
        }
    }

    void Update()
    {
        // the powder disappears into the rolling paper
        if (selected && assembly != null && assembly.IsRolling
            && powderLayer != null && powderLayer.activeSelf)
            powderLayer.SetActive(false);

#if UNITY_EDITOR
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            Interact();
#endif
    }
}