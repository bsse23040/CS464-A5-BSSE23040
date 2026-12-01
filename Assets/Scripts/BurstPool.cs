using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A pool for the burst a pickup leaves behind. The bursts are made once at Start and then only switched on,
/// moved and switched off again. Nothing is created or destroyed while the level is played, so there is
/// nothing for the garbage collector to pick up.
/// </summary>
public class BurstPool : MonoBehaviour
{
    public static BurstPool Instance { get; private set; }

    [SerializeField] ParticleSystem prefab;      // Stop Action: None, or it would destroy itself
    [SerializeField] int prewarm = 6;
    [SerializeField] float life = 1.2f;          // seconds, a little longer than the particles live

    readonly Stack<ParticleSystem> free = new Stack<ParticleSystem>(16);
    readonly List<ParticleSystem> busy = new List<ParticleSystem>(16);
    readonly List<float> endsAt = new List<float>(16);

    void Awake() { Instance = this; }

    void Start()
    {
        for (int i = 0; i < prewarm; i++) free.Push(Make());
    }

    ParticleSystem Make()
    {
        ParticleSystem burst = Instantiate(prefab, transform);
        burst.gameObject.SetActive(false);
        return burst;
    }

    public void Play(Vector3 at)
    {
        ParticleSystem burst = free.Count > 0 ? free.Pop() : Make();   // only grows if more are alive than ever before
        burst.transform.position = at;
        burst.gameObject.SetActive(true);
        burst.Play();
        busy.Add(burst);
        endsAt.Add(Time.time + life);
    }

    void Update()
    {
        for (int i = busy.Count - 1; i >= 0; i--)
        {
            if (Time.time < endsAt[i]) continue;
            busy[i].gameObject.SetActive(false);
            free.Push(busy[i]);
            busy.RemoveAt(i);
            endsAt.RemoveAt(i);
        }
    }
}
