using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Generuje las wokół pola: drzewa (i opcjonalnie krzaki/skały) w pierścieniu.
// - Jeśli wrzucisz prefaby do "Prefaby Drzew", użyje ich (np. Tree_01..05 z Simple Nature Pack).
// - Jeśli lista jest pusta, wygeneruje proste sosny z kodu (awaryjnie).
// Użycie: prawy klik na komponencie (trzy kropki) -> "Generuj las" / "Usuń las".
// Obiekt z tym skryptem trzymaj w pozycji (0,0,0) ze skalą (1,1,1).
public class LasGenerator : MonoBehaviour
{
    [Header("Rozmieszczenie (pierścień wokół pola)")]
    public Vector3 srodek = new Vector3(0f, 0f, 12f);
    public float promienMin = 38f;
    public float promienMax = 48f;
    public int liczbaDrzew = 80;
    public int ziarno = 1234;

    [Header("Drzewa z paczki (puste = sosny z kodu)")]
    public GameObject[] prefabyDrzew;
    public float skalaMin = 1f;
    public float skalaMax = 1.6f;
    [Tooltip("Przesuniecie w pionie, jesli drzewa wiszą nad ziemią albo tkwią w niej")]
    public float przesuniecieY = 0f;

    [Header("Dodatki z paczki (krzaki, skały) - opcjonalnie")]
    public GameObject[] prefabyDodatkow;
    public int liczbaDodatkow = 60;
    public float dodatkiPromienMin = 28f;
    public float dodatkiPromienMax = 48f;
    public float dodatkiSkalaMin = 1f;
    public float dodatkiSkalaMax = 1.8f;

    [Header("Sosny z kodu (awaryjnie)")]
    public float wysokoscMin = 7f;
    public float wysokoscMax = 12f;
    public int boki = 6;
    public Material materialLisci;
    public Material materialPnia;

    const string NazwaKontenera = "Las_wygenerowany";

    [ContextMenu("Generuj las")]
    public void Generuj()
    {
        Usun();

        var kontener = new GameObject(NazwaKontenera);
        kontener.transform.SetParent(transform, false);
        kontener.transform.localPosition = Vector3.zero;
        kontener.transform.localRotation = Quaternion.identity;
        kontener.transform.localScale = Vector3.one;

        var rnd = new System.Random(ziarno);

        if (prefabyDrzew != null && prefabyDrzew.Length > 0)
            Rozstaw(prefabyDrzew, liczbaDrzew, promienMin, promienMax, skalaMin, skalaMax, kontener.transform, rnd);
        else
            RozstawSosny(kontener.transform, rnd);

        if (prefabyDodatkow != null && prefabyDodatkow.Length > 0 && liczbaDodatkow > 0)
            Rozstaw(prefabyDodatkow, liczbaDodatkow, dodatkiPromienMin, dodatkiPromienMax,
                    dodatkiSkalaMin, dodatkiSkalaMax, kontener.transform, rnd);
    }

    [ContextMenu("Usuń las")]
    public void Usun()
    {
        var t = transform.Find(NazwaKontenera);
        if (t == null) return;
        if (Application.isPlaying) Destroy(t.gameObject);
        else DestroyImmediate(t.gameObject);
    }

    // ---------- prefaby z paczki ----------

    void Rozstaw(GameObject[] lista, int ile, float rMin, float rMax, float sMin, float sMax,
                 Transform rodzic, System.Random rnd)
    {
        for (int i = 0; i < ile; i++)
        {
            GameObject prefab = lista[rnd.Next(lista.Length)];
            if (prefab == null) continue;

            float kat = (float)(rnd.NextDouble() * Mathf.PI * 2.0);
            float r = Mathf.Lerp(rMin, rMax, (float)rnd.NextDouble());
            Vector3 poz = srodek + new Vector3(Mathf.Cos(kat) * r, przesuniecieY, Mathf.Sin(kat) * r);

            GameObject go = Stworz(prefab, rodzic);
            go.transform.position = poz;
            go.transform.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
            float s = Mathf.Lerp(sMin, sMax, (float)rnd.NextDouble());
            go.transform.localScale = prefab.transform.localScale * s;

            Przygotuj(go);
        }
    }

    GameObject Stworz(GameObject prefab, Transform rodzic)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab, rodzic);
#endif
        return Instantiate(prefab, rodzic);
    }

    // bez cieni i bez kolizji (żeby nie blokowały wzroku/teleportu), statyczne dla batchingu
    void Przygotuj(GameObject go)
    {
        foreach (var rend in go.GetComponentsInChildren<Renderer>(true))
        {
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;
        }
        foreach (var col in go.GetComponentsInChildren<Collider>(true))
            col.enabled = false;
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.isStatic = true;
    }

    // ---------- sosny z kodu (awaryjnie) ----------

    void RozstawSosny(Transform rodzic, System.Random rnd)
    {
        Material mPien = materialPnia != null ? materialPnia : NowyMaterial(new Color(0.25f, 0.15f, 0.08f));
        Material mLisc = materialLisci != null ? materialLisci : NowyMaterial(new Color(0.08f, 0.30f, 0.15f));

        // 3 warianty siatki, współdzielone przez wszystkie drzewa
        var warianty = new Mesh[3];
        for (int i = 0; i < warianty.Length; i++) warianty[i] = ZbudujSosne(rnd);

        for (int i = 0; i < liczbaDrzew; i++)
        {
            float kat = (float)(rnd.NextDouble() * Mathf.PI * 2.0);
            float r = Mathf.Lerp(promienMin, promienMax, (float)rnd.NextDouble());
            float wys = Mathf.Lerp(wysokoscMin, wysokoscMax, (float)rnd.NextDouble());
            float szer = Mathf.Lerp(0.85f, 1.2f, (float)rnd.NextDouble());

            var go = new GameObject("Sosna");
            go.transform.SetParent(rodzic, false);
            go.transform.position = srodek + new Vector3(Mathf.Cos(kat) * r, 0f, Mathf.Sin(kat) * r);
            go.transform.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
            go.transform.localScale = new Vector3(szer * wys / 10f, wys / 10f, szer * wys / 10f);

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = warianty[rnd.Next(warianty.Length)];
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = new[] { mPien, mLisc };

            Przygotuj(go);
        }
    }

    static Material NowyMaterial(Color kolor)
    {
        var m = new Material(Shader.Find("Unlit/Color"));
        m.color = kolor;
        return m;
    }

    // Sosna wysoka na 10 jednostek: pień (graniastosłup) + 3 stożki, 2 submeshe (0 = pień, 1 = liście)
    Mesh ZbudujSosne(System.Random rnd)
    {
        var v = new List<Vector3>();
        var pien = new List<int>();
        var liscie = new List<int>();

        int n = Mathf.Max(3, boki);
        float h = 10f;
        float pienH = h * 0.25f;
        float pienR = h * 0.04f;
        float wariant = Mathf.Lerp(0.9f, 1.15f, (float)rnd.NextDouble());

        // pień
        for (int i = 0; i < n; i++)
        {
            float a0 = 2f * Mathf.PI * i / n;
            float a1 = 2f * Mathf.PI * (i + 1) / n;
            Vector3 b0 = new Vector3(Mathf.Cos(a0) * pienR, 0f, Mathf.Sin(a0) * pienR);
            Vector3 b1 = new Vector3(Mathf.Cos(a1) * pienR, 0f, Mathf.Sin(a1) * pienR);
            Vector3 t0 = b0 + Vector3.up * pienH;
            Vector3 t1 = b1 + Vector3.up * pienH;
            Tri(v, pien, b0, t0, t1);
            Tri(v, pien, b0, t1, b1);
        }

        // korona: 3 stożki
        for (int w = 0; w < 3; w++)
        {
            float y0 = h * 0.15f + w * h * 0.22f;
            float wys = h * 0.38f;
            float r = h * 0.28f * (1f - w * 0.25f) * wariant;
            Vector3 szczyt = new Vector3(0f, y0 + wys, 0f);

            for (int i = 0; i < n; i++)
            {
                float a0 = 2f * Mathf.PI * i / n;
                float a1 = 2f * Mathf.PI * (i + 1) / n;
                Vector3 b0 = new Vector3(Mathf.Cos(a0) * r, y0, Mathf.Sin(a0) * r);
                Vector3 b1 = new Vector3(Mathf.Cos(a1) * r, y0, Mathf.Sin(a1) * r);
                Tri(v, liscie, b0, szczyt, b1);
            }
        }

        var m = new Mesh();
        m.name = "Sosna";
        m.SetVertices(v);
        m.subMeshCount = 2;
        m.SetTriangles(pien, 0);
        m.SetTriangles(liscie, 1);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    // osobne wierzchołki na każdy trójkąt = płaskie cieniowanie (styl low-poly)
    static void Tri(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c)
    {
        int i = v.Count;
        v.Add(a); v.Add(b); v.Add(c);
        t.Add(i); t.Add(i + 1); t.Add(i + 2);
    }
}