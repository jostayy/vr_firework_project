using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class ElementContainer : Interactive
{
    [FormerlySerializedAs("skladanie")] public RocketAssembly assembly;
    [FormerlySerializedAs("kolor")] public string color = "blue";   // blue, green, red, yellow, orange, violet, pink (see ElementColors)

    [Header("Pouring effect (optional)")]
    [FormerlySerializedAs("podswietlenie")] public GameObject ball;          // the ball above the container
    [FormerlySerializedAs("proszek")] public ParticleSystem powder;          // shared powder stream
    [FormerlySerializedAs("punktSypania")] public Transform pourPoint;       // point above the paper where the ball pours
    [FormerlySerializedAs("czasLotu")] public float flightTime = 0.6f;
    [FormerlySerializedAs("czasSypania")] public float pourTime = 1.5f;
    public float arcHeight = 0.25f;      // the ball flies in a small arc
    [Range(0.2f, 1f)] public float emptyScale = 0.5f;   // the ball shrinks to this size while it pours

    [Header("Sound (optional)")]
    public AudioClip pourSound;      // played when the powder starts to pour

    Vector3 homePosition;
    Vector3 homeScale = Vector3.one;

    void Awake()
    {
        if (ball != null)
        {
            homePosition = ball.transform.position;
            homeScale = ball.transform.localScale;
        }
        Hide();
        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public new void Interact()
    {
        if (assembly == null) return;
        var result = assembly.ToggleColor(color);
        if (result == RocketAssembly.ColorResult.Added)
        {
            StopAllCoroutines();
            StartCoroutine(Sequence());
        }
        else if (result == RocketAssembly.ColorResult.Removed)
        {
            Clear();
        }
    }

    // called by RocketAssembly after rolling, and when this colour is taken away
    public void Clear()
    {
        StopAllCoroutines();
        Hide();
        if (assembly != null) assembly.rollingBlocked = false;
    }

    IEnumerator Sequence()
    {
        Color c = ElementColors.FromName(color);
        assembly.rollingBlocked = true;

        Transform ballTransform = ball != null ? ball.transform : null;
        Vector3 target = pourPoint != null ? pourPoint.position
                       : (ballTransform != null ? ballTransform.position : transform.position);

        if (ballTransform != null)
        {
            ballTransform.position = homePosition;
            ballTransform.localScale = homeScale;
            ball.SetActive(true);
            var r = ball.GetComponentInChildren<Renderer>();
            if (r != null) r.material.color = c;

            float t = 0f;
            while (t < flightTime)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / flightTime);
                ballTransform.position = Vector3.Lerp(homePosition, target, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * arcHeight);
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

        if (pourSound != null) AudioSource.PlayClipAtPoint(pourSound, target);

        // a segment in this colour grows on the paper
        assembly.PowderLanded(color, pourTime);
        float pourElapsed = 0f;
        while (pourElapsed < pourTime)
        {
            pourElapsed += Time.deltaTime;
            if (ballTransform != null)
            {
                // the ball empties: it shrinks and trembles a little
                float k = Mathf.Clamp01(pourElapsed / pourTime);
                ballTransform.localScale = Vector3.Lerp(homeScale, homeScale * emptyScale, k);
                ballTransform.position = target + new Vector3(Mathf.Sin(Time.time * 45f), 0f, Mathf.Cos(Time.time * 38f)) * 0.01f;
            }
            yield return null;
        }

        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (ballTransform != null)
        {
            ball.SetActive(false);
            ballTransform.position = homePosition;
            ballTransform.localScale = homeScale;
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
        if (powder != null) powder.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

#if UNITY_EDITOR
    void Update()
    {
        // Editor testing only: click the container with the mouse in the Game view.
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            Interact();
    }
#endif
}