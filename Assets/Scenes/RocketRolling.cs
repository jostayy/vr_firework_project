using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class RocketRolling : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Header("Objects")]
    [FormerlySerializedAs("papier")] public Transform paper;     // rocket_paper
    [FormerlySerializedAs("rakieta")] public Transform rocket;   // rocket_fin

    [Header("Rolling")]
    [FormerlySerializedAs("czas")] public float duration = 2.2f;
    [FormerlySerializedAs("osSkracaniaPapieru")] public Axis paperShrinkAxis = Axis.Y;
    [Range(0.02f, 1f)] [FormerlySerializedAs("minimalnaSkalaPapieru")] public float minPaperScale = 0.03f;

    [Header("Rocket")]
    [Range(0.05f, 1f)] [FormerlySerializedAs("poczatkowaSkalaRakiety")] public float startRocketScale = 0.25f;
    [FormerlySerializedAs("przesuniecieStartu")] public Vector3 startOffset = Vector3.zero;   // in the parent's space, relative to the final position
    [FormerlySerializedAs("osObrotu")] public Vector3 spinAxis = Vector3.right;               // rocket's local spin axis
    [FormerlySerializedAs("obroty")] public float turns = 2f;

    Vector3 paperScale, rocketScale, rocketPosition;
    Quaternion rocketRotation;
    bool saved;

    void Awake()
    {
        Save();
        Restore();
    }

    void Save()
    {
        if (paper == null || rocket == null) return;
        paperScale = paper.localScale;
        rocketScale = rocket.localScale;
        rocketPosition = rocket.localPosition;
        rocketRotation = rocket.localRotation;
        saved = true;
    }

    // resting state: full paper, rocket hidden
    void Restore()
    {
        if (!saved) return;
        paper.localScale = paperScale;
        rocket.localScale = rocketScale;
        rocket.localPosition = rocketPosition;
        rocket.localRotation = rocketRotation;
        rocket.gameObject.SetActive(false);
    }

    public IEnumerator Play()
    {
        if (!saved) Save();
        if (!saved) yield break;

        rocket.gameObject.SetActive(true);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            Apply(Mathf.Clamp01(t));
            yield return null;
        }
        Apply(1f);
        yield return new WaitForSeconds(0.25f);   // a moment to show the finished rocket
        Restore();
    }

    void Apply(float k)
    {
        float smooth = Mathf.SmoothStep(0f, 1f, k);

        // the paper shrinks
        Vector3 ps = paperScale;
        float f = Mathf.Lerp(1f, minPaperScale, smooth);
        switch (paperShrinkAxis)
        {
            case Axis.X: ps.x *= f; break;
            case Axis.Y: ps.y *= f; break;
            default: ps.z *= f; break;
        }
        paper.localScale = ps;

        // the rocket grows (with a spring), moves and spins
        float scale = Mathf.Lerp(startRocketScale, 1f, EaseOutBack(k));
        rocket.localScale = rocketScale * scale;
        rocket.localPosition = rocketPosition + startOffset * (1f - smooth);
        float angle = 360f * turns * (1f - smooth);
        rocket.localRotation = rocketRotation * Quaternion.AngleAxis(angle, spinAxis.normalized);
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.4f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    [ContextMenu("Test rolling")]
    void Test()
    {
        if (Application.isPlaying) StartCoroutine(Play());
    }
}