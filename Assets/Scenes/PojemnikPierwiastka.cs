using System.Collections;
using UnityEngine;

public class PojemnikPierwiastka : Interactive
{
    public RakietaSkladanie skladanie;
    public string kolor = "blue";

    [Header("Efekt sypania (opcjonalnie)")]
    public GameObject podswietlenie;     // kulka nad pojemnikiem
    public ParticleSystem proszek;       // wspólny strumień proszku
    public Transform punktSypania;       // punkt nad papierem, nad którym kulka sypie
    public GameObject warstwaProszku;    // płaski obiekt na papierze (bez collidera)
    public float czasLotu = 0.6f;
    public float czasSypania = 1.5f;

    Vector3 domPozycja;
    Vector3 skalaWarstwy = Vector3.one;
    bool wybrany;

    void Awake()
    {
        if (podswietlenie != null) domPozycja = podswietlenie.transform.position;
        if (warstwaProszku != null && warstwaProszku.transform.localScale.sqrMagnitude > 0f)
            skalaWarstwy = warstwaProszku.transform.localScale;
        Ukryj();
        if (proszek != null) proszek.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public new void Interact()
    {
        if (skladanie == null) return;
        bool jestWybrany = skladanie.PrzelaczKolor(kolor);
        if (jestWybrany)
        {
            wybrany = true;
            StopAllCoroutines();
            StartCoroutine(Sekwencja());
        }
        else
        {
            Wyczysc();
        }
    }

    // wywoływane przez RakietaSkladanie po zwinięciu i przy zmianie koloru
    public void Wyczysc()
    {
        StopAllCoroutines();
        wybrany = false;
        Ukryj();
        if (skladanie != null) skladanie.blokadaZwijania = false;
    }

    IEnumerator Sekwencja()
    {
        Color c = KolorZNazwy(kolor);
        skladanie.blokadaZwijania = true;

        Transform kulka = podswietlenie != null ? podswietlenie.transform : null;
        Vector3 cel = punktSypania != null ? punktSypania.position
                    : (kulka != null ? kulka.position : transform.position);

        if (kulka != null)
        {
            kulka.position = domPozycja;
            podswietlenie.SetActive(true);
            var r = podswietlenie.GetComponentInChildren<Renderer>();
            if (r != null) r.material.color = c;

            float t = 0f;
            while (t < czasLotu)
            {
                t += Time.deltaTime;
                kulka.position = Vector3.Lerp(domPozycja, cel, Mathf.SmoothStep(0f, 1f, t / czasLotu));
                yield return null;
            }
            kulka.position = cel;
        }

        if (proszek != null)
        {
            proszek.transform.position = cel;
            var main = proszek.main;
            main.startColor = c;
            main.loop = true;
            proszek.Clear();
            proszek.Play();
        }

        if (warstwaProszku != null)
        {
            warstwaProszku.SetActive(true);
            var rw = warstwaProszku.GetComponent<Renderer>();
            if (rw != null) rw.material.color = c;
        }

        float s = 0f;
        while (s < czasSypania)
        {
            s += Time.deltaTime;
            if (warstwaProszku != null)
                warstwaProszku.transform.localScale =
                    Vector3.Lerp(skalaWarstwy * 0.2f, skalaWarstwy, s / czasSypania);
            yield return null;
        }

        if (proszek != null) proszek.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (kulka != null)
        {
            podswietlenie.SetActive(false);
            kulka.position = domPozycja;
        }
        skladanie.blokadaZwijania = false;
    }

    void Ukryj()
    {
        if (podswietlenie != null)
        {
            podswietlenie.SetActive(false);
            podswietlenie.transform.position = domPozycja;
        }
        if (warstwaProszku != null) warstwaProszku.SetActive(false);
        if (proszek != null) proszek.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    static Color KolorZNazwy(string k)
    {
        switch (k)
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
        // proszek znika w zwijanym papierze
        if (wybrany && skladanie != null && skladanie.Zwija
            && warstwaProszku != null && warstwaProszku.activeSelf)
            warstwaProszku.SetActive(false);

#if UNITY_EDITOR
        var mysz = UnityEngine.InputSystem.Mouse.current;
        if (mysz == null || !mysz.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray promien = Camera.main.ScreenPointToRay(mysz.position.ReadValue());
        if (Physics.Raycast(promien, out RaycastHit trafienie) && trafienie.collider.gameObject == gameObject)
            Interact();
#endif
    }
}