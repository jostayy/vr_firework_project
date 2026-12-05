using System.Collections;
using UnityEngine;

// A container in the world that adds a rocket effect (Mg+Al = strobe, C = golden curtain, Ti = sparks) to the next rocket.
// Works like a salt container: the ball flies to the paper, pours, and a layer in the effect colour appears on the paper.
// Click again to take the effect back. The effect is used up when the paper is rolled.
// Put it on the same object as the collider.
public class EffectContainer : Interactive
{
    [Header("What this container does")]
    public FireworkController launcher;                       // the launcher (Raquet) from the scene
    public RocketAssembly assembly;                           // optional, but recommended
    public FireworkEffect effect = FireworkEffect.Charcoal;   // Charcoal = C, Strobe = Mg+Al, Sparks = Ti

    [Header("Look on the paper")]
    public Color effectColor = Color.white;    // colour of the powder and of the layer on the paper
    public GameObject ball;                    // the ball above the container (hidden until the effect is added, then flies to the paper)
    public Transform pourPoint;                // point above the paper where the ball pours
    public ParticleSystem powder;              // optional: the shared powder stream
    public GameObject effectLayer;             // small flat object on the paper (no collider) - copy of PowderLayer
    public GameObject indicator;               // optional glow or ring shown while the effect is on
    public float flightTime = 0.6f;
    public float pourTime = 1f;

    [Header("Sound (optional)")]
    public AudioClip pourSound;                // played when the effect reaches the paper

    Vector3 homePosition;
    Vector3 layerScale = Vector3.one;
    Coroutine running;
    bool usedPowder;
    bool lastState;
    bool stateKnown;

    void Awake()
    {
        if (ball != null)
        {
            homePosition = ball.transform.position;
            ball.SetActive(false);   // like the salt balls: visible only while flying
        }
        if (effectLayer != null && effectLayer.transform.localScale.sqrMagnitude > 0f)
            layerScale = effectLayer.transform.localScale;
    }

    void Start()
    {
        // start in sync with the launcher, without any animation
        lastState = IsOn();
        stateKnown = true;
        if (indicator != null) indicator.SetActive(lastState);
        if (effectLayer != null)
        {
            effectLayer.SetActive(lastState);
            if (lastState) effectLayer.transform.localScale = layerScale;
        }
    }

    public new void Interact()
    {
        if (launcher == null) return;
        if (assembly != null && assembly.IsRolling) return;   // not while the paper is rolling
        launcher.ToggleEffect(effect);
        Refresh(false);
    }

    bool IsOn()
    {
        if (launcher == null) return false;
        switch (effect)
        {
            case FireworkEffect.Charcoal: return launcher.charcoalEffect;
            case FireworkEffect.Strobe:   return launcher.strobeEffect;
            case FireworkEffect.Sparks:   return launcher.sparksEffect;
        }
        return false;
    }

    // plays the animation whenever the state of the effect changes (also when it is changed from somewhere else)
    void Refresh(bool onlyIfChanged)
    {
        bool on = IsOn();
        if (stateKnown && on == lastState) return;
        stateKnown = true;
        lastState = on;

        if (indicator != null) indicator.SetActive(on);
        if (running != null) { StopCoroutine(running); running = null; }

        if (on) running = StartCoroutine(Pour());
        else Hide();
    }

    IEnumerator Pour()
    {
        Transform ballTransform = ball != null ? ball.transform : null;
        Vector3 target = pourPoint != null ? pourPoint.position
                       : (ballTransform != null ? ballTransform.position : transform.position);

        if (ballTransform != null)
        {
            ballTransform.position = homePosition;
            ball.SetActive(true);
            float t = 0f;
            while (t < flightTime)
            {
                t += Time.deltaTime;
                ballTransform.position = Vector3.Lerp(homePosition, target, Mathf.SmoothStep(0f, 1f, t / flightTime));
                yield return null;
            }
            ballTransform.position = target;
        }

        if (pourSound != null) AudioSource.PlayClipAtPoint(pourSound, target);

        // the powder stream is shared with the salts - do not touch it while a salt is pouring
        usedPowder = false;
        if (powder != null && (assembly == null || !assembly.rollingBlocked))
        {
            usedPowder = true;
            powder.transform.position = target;
            var main = powder.main;
            main.startColor = effectColor;
            main.loop = true;
            powder.Clear();
            powder.Play();
        }

        if (effectLayer != null)
        {
            effectLayer.SetActive(true);
            var layerRenderer = effectLayer.GetComponent<Renderer>();
            if (layerRenderer != null) layerRenderer.material.color = effectColor;
        }

        float s = 0f;
        while (s < pourTime)
        {
            s += Time.deltaTime;
            if (effectLayer != null)
                effectLayer.transform.localScale = Vector3.Lerp(layerScale * 0.2f, layerScale, s / pourTime);
            yield return null;
        }

        if (usedPowder) { powder.Stop(true, ParticleSystemStopBehavior.StopEmitting); usedPowder = false; }
        if (ballTransform != null)
        {
            ball.SetActive(false);
            ballTransform.position = homePosition;
        }
        running = null;
    }

    void Hide()
    {
        if (usedPowder && powder != null) { powder.Stop(true, ParticleSystemStopBehavior.StopEmitting); usedPowder = false; }
        if (ball != null)
        {
            ball.SetActive(false);
            ball.transform.position = homePosition;
        }
        if (effectLayer != null) effectLayer.SetActive(false);
    }

    void Update()
    {
        Refresh(true);

        // the layer disappears into the rolling paper
        if (lastState && assembly != null && assembly.IsRolling
            && effectLayer != null && effectLayer.activeSelf)
            effectLayer.SetActive(false);

#if UNITY_EDITOR
        // Editor testing only: click the container with the mouse in the Game view.
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            Interact();
#endif
    }
}