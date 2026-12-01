using UnityEngine;

/// <summary>
/// A lamp that breathes. Perlin noise moves smoothly and repeats the same way every run,
/// where Random.value would only jitter. It is only for realtime lamps: a baked lamp cannot change.
/// </summary>
[RequireComponent(typeof(Light))]
public class LampBreath : MonoBehaviour
{
    [SerializeField] float amount = 0.18f;    // part of the intensity it moves up and down
    [SerializeField] float speed = 2.5f;
    [SerializeField] float seed = 7.3f;       // two lamps with different seeds do not move together

    Light lamp;
    float rest;

    void Awake()
    {
        lamp = GetComponent<Light>();
        rest = lamp.intensity;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;   // -1 to 1
        lamp.intensity = rest * (1f + noise * amount);
    }
}
