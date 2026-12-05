using UnityEngine;

// Makes a lamp flicker very slightly, like a real lamp or a candle. Put it on the Light object.
[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    [Range(0f, 0.3f)] public float amount = 0.08f;   // how much the brightness changes (0.08 = about 8 %)
    public float speed = 2.5f;                       // how fast it changes

    Light lamp;
    float baseIntensity;
    float seed;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;   // -0.5 ... 0.5
        lamp.intensity = baseIntensity * (1f + noise * 2f * amount);
    }
}