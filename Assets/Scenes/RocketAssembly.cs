using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class RocketAssembly : MonoBehaviour
{
    [Header("References")]
    [FormerlySerializedAs("wyrzutnia")] public FireworkController launcher;
    public Animator animator;
    [FormerlySerializedAs("nazwaStanu")] public string stateName = "roll";
    [FormerlySerializedAs("zwijanie")] public RocketRolling rolling;      // if set, it replaces the Animator
    [FormerlySerializedAs("pojemniki")] public ElementContainer[] containers;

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

    struct LoadedRocket { public string color; public bool charcoal, strobe, sparks; }

    readonly List<LoadedRocket> queue = new List<LoadedRocket>();
    string selectedColor = "";
    bool rollingNow, launching;
    float clipLength = 2f;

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
        RefreshRack();
        ShowMessage("");
    }

    // Returns true if the colour is now selected, false if it was deselected or selection is blocked.
    public bool ToggleColor(string color)
    {
        if (rollingNow || launching) return false;

        if (selectedColor == color)
        {
            selectedColor = "";
            return false;
        }
        selectedColor = color;
        foreach (var c in containers)
            if (c != null && c.color != color) c.Clear();
        return true;
    }

    public void Roll()
    {
        if (rollingNow || launching) return;
        if (selectedColor == "") { ShowMessage("Choose a metal salt first"); return; }
        if (rollingBlocked) { ShowMessage("Wait, the powder is still pouring"); return; }
        if (queue.Count >= maxRockets) { ShowMessage("Rack is full - launch the rockets"); return; }
        StartCoroutine(RollCoroutine());
    }

    IEnumerator RollCoroutine()
    {
        rollingNow = true;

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
            color = selectedColor,
            charcoal = launcher.charcoalEffect,
            strobe = launcher.strobeEffect,
            sparks = launcher.sparksEffect
        });

        selectedColor = "";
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
            launcher.Launch(r.color, r.charcoal, r.strobe, r.sparks);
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
}