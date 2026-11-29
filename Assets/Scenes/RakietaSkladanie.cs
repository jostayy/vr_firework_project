using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RakietaSkladanie : MonoBehaviour
{
    [Header("Połączenia")]
    public FireworkController wyrzutnia;      // Raquet ze sceny
    public Animator animator;                 // Animator z obiektu Roll_animation
    public string nazwaStanu = "roll";        // nazwa animacji
    public PojemnikPierwiastka[] pojemniki;   // 4 pojemniki

    [Header("Ustawienia")]
    public int maksKolorow = 3;
    public float odstepMiedzyRakietami = 0.6f;

    private List<string> wybrane = new List<string>();
    private bool trwa = false;
    private float dlugoscAnimacji = 1f;

    void Awake()
    {
        if (animator != null)
        {
            animator.Play(nazwaStanu, 0, 0f);
            animator.speed = 0f;   // animacja stoi na początku, dopóki nie klikniesz LAUNCH
            if (animator.runtimeAnimatorController != null)
            {
                foreach (var klip in animator.runtimeAnimatorController.animationClips)
                    if (klip.name == nazwaStanu) dlugoscAnimacji = klip.length;
            }
        }
    }

    // Zwraca true, jeśli kolor jest teraz zaznaczony
    public bool PrzelaczKolor(string kolor)
    {
        if (trwa) return wybrane.Contains(kolor);
        if (wybrane.Contains(kolor)) { wybrane.Remove(kolor); return false; }
        if (wybrane.Count >= maksKolorow) return false;
        wybrane.Add(kolor);
        return true;
    }

    public void Odpal()
    {
        if (trwa || wybrane.Count == 0 || wyrzutnia == null) return;
        StartCoroutine(Sekwencja());
    }

    IEnumerator Sekwencja()
    {
        trwa = true;
        if (animator != null)
        {
            animator.speed = 1f;
            animator.Play(nazwaStanu, 0, 0f);
            yield return new WaitForSeconds(dlugoscAnimacji);
        }

        foreach (string kolor in wybrane)
        {
            wyrzutnia.UstawKolorIOdpal(kolor);
            yield return new WaitForSeconds(odstepMiedzyRakietami);
        }

        // powrót do stanu początkowego
        wybrane.Clear();
        foreach (var p in pojemniki) if (p != null) p.Wyczysc();
        if (animator != null) { animator.Play(nazwaStanu, 0, 0f); animator.speed = 0f; }
        trwa = false;
    }
}