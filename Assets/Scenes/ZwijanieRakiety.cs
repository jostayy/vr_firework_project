using System.Collections;
using UnityEngine;

public class ZwijanieRakiety : MonoBehaviour
{
    public enum Os { X, Y, Z }

    [Header("Obiekty")]
    public Transform papier;     // rocket_paper
    public Transform rakieta;    // rocket_fin

    [Header("Zwijanie")]
    public float czas = 2.2f;
    public Os osSkracaniaPapieru = Os.Y;
    [Range(0.02f, 1f)] public float minimalnaSkalaPapieru = 0.03f;

    [Header("Rakieta")]
    [Range(0.05f, 1f)] public float poczatkowaSkalaRakiety = 0.25f;
    public Vector3 przesuniecieStartu = Vector3.zero;   // w układzie rodzica, względem końcowej pozycji
    public Vector3 osObrotu = Vector3.right;            // lokalna oś obrotu rakiety
    public float obroty = 2f;

    Vector3 skalaPapieru, skalaRakiety, pozycjaRakiety;
    Quaternion rotacjaRakiety;
    bool zapisano;

    void Awake()
    {
        Zapisz();
        Przywroc();
    }

    void Zapisz()
    {
        if (papier == null || rakieta == null) return;
        skalaPapieru = papier.localScale;
        skalaRakiety = rakieta.localScale;
        pozycjaRakiety = rakieta.localPosition;
        rotacjaRakiety = rakieta.localRotation;
        zapisano = true;
    }

    // stan spoczynkowy: pełny papier, rakiety nie widać
    void Przywroc()
    {
        if (!zapisano) return;
        papier.localScale = skalaPapieru;
        rakieta.localScale = skalaRakiety;
        rakieta.localPosition = pozycjaRakiety;
        rakieta.localRotation = rotacjaRakiety;
        rakieta.gameObject.SetActive(false);
    }

    public IEnumerator Graj()
    {
        if (!zapisano) Zapisz();
        if (!zapisano) yield break;

        rakieta.gameObject.SetActive(true);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / czas;
            Ustaw(Mathf.Clamp01(t));
            yield return null;
        }
        Ustaw(1f);
        yield return new WaitForSeconds(0.25f);   // chwila na pokazanie gotowej rakiety
        Przywroc();
    }

    void Ustaw(float k)
    {
        float gladkie = Mathf.SmoothStep(0f, 1f, k);

        // papier skraca się
        Vector3 sp = skalaPapieru;
        float f = Mathf.Lerp(1f, minimalnaSkalaPapieru, gladkie);
        switch (osSkracaniaPapieru)
        {
            case Os.X: sp.x *= f; break;
            case Os.Y: sp.y *= f; break;
            default: sp.z *= f; break;
        }
        papier.localScale = sp;

        // rakieta rośnie (ze sprężynowaniem), przesuwa się i obraca
        float skala = Mathf.Lerp(poczatkowaSkalaRakiety, 1f, EaseOutBack(k));
        rakieta.localScale = skalaRakiety * skala;
        rakieta.localPosition = pozycjaRakiety + przesuniecieStartu * (1f - gladkie);
        float kat = 360f * obroty * (1f - gladkie);
        rakieta.localRotation = rotacjaRakiety * Quaternion.AngleAxis(kat, osObrotu.normalized);
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.4f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    [ContextMenu("Test zwijania")]
    void Test()
    {
        if (Application.isPlaying) StartCoroutine(Graj());
    }
}