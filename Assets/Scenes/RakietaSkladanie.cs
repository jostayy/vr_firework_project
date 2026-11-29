using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RakietaSkladanie : MonoBehaviour
{
    [Header("Odniesienia")]
    public FireworkController wyrzutnia;
    public Animator animator;
    public string nazwaStanu = "roll";
    public ZwijanieRakiety zwijanie;      // jeśli ustawione, zastępuje Animator
    public PojemnikPierwiastka[] pojemniki;

    [Header("Bezpieczeństwo i odpalanie")]
    public Transform gracz;
    public float minDystans = 10f;
    public float opoznienieLontu = 3f;
    public float odstepMiedzyRakietami = 0.6f;

    [Header("Stojak")]
    public int maksRakiet = 8;
    public GameObject[] gotoweRakiety;

    [Header("Komunikaty (opcjonalnie)")]
    public TMP_Text komunikat;

    struct Zaladowana { public string kolor; public bool wegiel, strobe, iskry; }

    readonly List<Zaladowana> kolejka = new List<Zaladowana>();
    string wybranyKolor = "";
    bool zwija, odpalanie;
    float dlugoscKlipu = 2f;

    public bool Zwija => zwija;
    [HideInInspector] public bool blokadaZwijania;

    void Awake()
    {
        if (pojemniki == null || pojemniki.Length == 0)
            pojemniki = FindObjectsByType<PojemnikPierwiastka>(FindObjectsSortMode.None);

        if (zwijanie == null && animator != null)
        {
            var clips = animator.runtimeAnimatorController.animationClips;
            foreach (var c in clips)
                if (c.name == nazwaStanu) dlugoscKlipu = c.length;
            if (clips.Length > 0 && dlugoscKlipu == 2f) dlugoscKlipu = clips[0].length;

            animator.Play(nazwaStanu, 0, 0f);
            animator.Update(0f);
            animator.speed = 0f;
        }
        OdswiezStojak();
        Komunikat("");
    }

    public bool PrzelaczKolor(string kolor)
    {
        if (zwija || odpalanie) return false;

        if (wybranyKolor == kolor)
        {
            wybranyKolor = "";
            return false;
        }
        wybranyKolor = kolor;
        foreach (var p in pojemniki)
            if (p != null && p.kolor != kolor) p.Wyczysc();
        return true;
    }

    public void Zwin()
    {
        if (zwija || odpalanie) return;
        if (wybranyKolor == "") { Komunikat("Najpierw wybierz sól metalu"); return; }
        if (blokadaZwijania) { Komunikat("Poczekaj, proszek się sypie"); return; }
        if (kolejka.Count >= maksRakiet) { Komunikat("Stojak pełny – odpal rakiety"); return; }
        StartCoroutine(ZwijajCoroutine());
    }

    IEnumerator ZwijajCoroutine()
    {
        zwija = true;

        if (zwijanie != null)
        {
            yield return StartCoroutine(zwijanie.Graj());
        }
        else
        {
            animator.speed = 1f;
            animator.Play(nazwaStanu, 0, 0f);
            yield return new WaitForSeconds(dlugoscKlipu);
        }

        kolejka.Add(new Zaladowana
        {
            kolor = wybranyKolor,
            wegiel = wyrzutnia.weglowyEfekt,
            strobe = wyrzutnia.strobeEfekt,
            iskry = wyrzutnia.iskryEfekt
        });

        wybranyKolor = "";
        foreach (var p in pojemniki) if (p != null) p.Wyczysc();

        if (zwijanie == null)
        {
            animator.Play(nazwaStanu, 0, 0f);
            animator.Update(0f);
            animator.speed = 0f;
        }

        OdswiezStojak();
        Komunikat("Rakiet na stojaku: " + kolejka.Count);
        zwija = false;
    }

    public void Odpal()
    {
        if (zwija || odpalanie) return;
        if (kolejka.Count == 0) { Komunikat("Brak rakiet – zwiń papier"); return; }

        if (gracz != null && wyrzutnia != null)
        {
            Vector3 d = gracz.position - wyrzutnia.transform.position;
            d.y = 0;
            if (d.magnitude < minDystans)
            {
                Komunikat("Za blisko! Teleportuj się na bezpieczną odległość");
                return;
            }
        }
        StartCoroutine(OdpalCoroutine());
    }

    IEnumerator OdpalCoroutine()
    {
        odpalanie = true;
        for (int t = Mathf.CeilToInt(opoznienieLontu); t > 0; t--)
        {
            Komunikat("Odpalam za " + t + "…  wybierz miejsce do oglądania");
            yield return new WaitForSeconds(1f);
        }
        Komunikat("");

        var kopia = new List<Zaladowana>(kolejka);
        kolejka.Clear();
        OdswiezStojak();

        foreach (var z in kopia)
        {
            wyrzutnia.UstawKolorIOdpal(z.kolor, z.wegiel, z.strobe, z.iskry);
            yield return new WaitForSeconds(odstepMiedzyRakietami);
        }
        odpalanie = false;
    }

    void OdswiezStojak()
    {
        if (gotoweRakiety == null) return;
        for (int i = 0; i < gotoweRakiety.Length; i++)
            if (gotoweRakiety[i] != null) gotoweRakiety[i].SetActive(i < kolejka.Count);
    }

    void Komunikat(string t)
    {
        if (komunikat != null) komunikat.text = t;
        if (!string.IsNullOrEmpty(t)) Debug.Log(t);
    }
}