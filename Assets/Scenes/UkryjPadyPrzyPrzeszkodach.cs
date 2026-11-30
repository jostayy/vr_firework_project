using System.Collections.Generic;
using UnityEngine;

// Chowa te pady (dzieci tego obiektu), które nachodziłyby na wskazane obiekty
// (kontenery, papier, przycisk LAUNCH, stół). Pady zostają dziećmi Playera i jeżdżą z graczem.
// Powieś na obiekcie PadyTeleportu (rodzic padów) i wypełnij listę "Przeszkody".
public class UkryjPadyPrzyPrzeszkodach : MonoBehaviour
{
    [Tooltip("Obiekty, na które pady nie mogą nachodzić (kontenery, Roll_animation, stół...). NIE dawaj tu ziemi ani Proszku.")]
    public Transform[] przeszkody;

    [Tooltip("Promień pada w metrach (połowa jego szerokości)")]
    public float promienPada = 1.2f;

    [Tooltip("Dodatkowy zapas wokół przeszkód (m)")]
    public float margines = 0.3f;

    public float odstepSprawdzania = 0.2f;

    float nastepneSprawdzenie;
    readonly List<Bounds> pola = new List<Bounds>();
    static readonly List<Renderer> bufor = new List<Renderer>();

    void Update()
    {
        if (Time.time < nastepneSprawdzenie) return;
        nastepneSprawdzenie = Time.time + odstepSprawdzania;

        ZbierzPola();

        foreach (Transform pad in transform)
        {
            bool przeszkadza = Przeszkadza(pad.position);
            if (pad.gameObject.activeSelf == przeszkadza)
                pad.gameObject.SetActive(!przeszkadza);
        }
    }

    // granice wszystkich przeszkód liczymy raz na sprawdzenie
    void ZbierzPola()
    {
        pola.Clear();
        if (przeszkody == null) return;

        foreach (Transform t in przeszkody)
        {
            if (t == null || !t.gameObject.activeInHierarchy) continue;
            t.GetComponentsInChildren(false, bufor);
            foreach (Renderer r in bufor)
            {
                if (r is ParticleSystemRenderer) continue;   // cząsteczki mają ogromne granice
                pola.Add(r.bounds);
            }
        }
    }

    bool Przeszkadza(Vector3 p)
    {
        float zapas = promienPada + margines;
        foreach (Bounds b in pola)
        {
            float dx = Mathf.Max(b.min.x - p.x, 0f, p.x - b.max.x);
            float dz = Mathf.Max(b.min.z - p.z, 0f, p.z - b.max.z);
            if (dx * dx + dz * dz < zapas * zapas) return true;
        }
        return false;
    }
}