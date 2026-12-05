using UnityEngine;

// One place for the small interface sounds. Put it on an empty object in the scene (e.g. "GameSounds"),
// drag the sound files into the fields, and the buttons and containers play them.
public class GameSounds : MonoBehaviour
{
    public static GameSounds Instance { get; private set; }

    [Header("Sounds (optional)")]
    public AudioClip click;                       // a button or container was pressed
    [Range(0f, 1f)] public float clickVolume = 0.7f;

    AudioSource source;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D: equally loud wherever the player stands
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Safe to call even when there is no GameSounds object or no sound assigned.
    public static void Click()
    {
        if (Instance != null && Instance.click != null)
            Instance.source.PlayOneShot(Instance.click, Instance.clickVolume);
    }
}