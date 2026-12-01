using TMPro;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// Three lines on the HUD of a development build: the frame time, the batches and the bytes allocated.
/// They are the same counters the Profiler shows. The text changes four times a second, and it is written with
/// TMP's number formatting, which does not make a new string, so the overlay does not add to what it measures.
/// In a release build it switches itself off.
///
/// "Batches Count" is the counter to read. Unity 6000.6, which this was made in, does not have it any more
/// (asking for it gives 0 and no error). There the batches are the sum of the draw call counters it does have.
/// </summary>
public class FrameStats : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text label;
    [SerializeField] float interval = 0.25f;

    static readonly string[] Parts =
    {
        "Standard Draw Calls Count", "SRP Batcher Draw Calls Count", "BRG Draw Calls Count",
        "Static Batches Count", "Dynamic Batches Count", "Instanced Batches Count"
    };

    ProfilerRecorder batches;
    ProfilerRecorder[] parts;
    ProfilerRecorder gcAlloc;
    float time;
    int frames;
    long worstAlloc;

    void Awake()
    {
        if (!Debug.isDebugBuild) { panel.SetActive(false); enabled = false; }
    }

    void OnEnable()
    {
        // the names have to be exact: a wrong one reads 0 without any error
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        if (batches.Valid) return;
        parts = new ProfilerRecorder[Parts.Length];
        for (int i = 0; i < Parts.Length; i++) parts[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, Parts[i]);
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
        if (parts == null) return;
        for (int i = 0; i < parts.Length; i++) parts[i].Dispose();
        parts = null;
    }

    long Batches()
    {
        if (parts == null) return batches.LastValue;
        long sum = 0;
        for (int i = 0; i < parts.Length; i++) sum += parts[i].LastValue;
        return sum;
    }

    void Update()
    {
        time += Time.unscaledDeltaTime;
        frames++;
        if (gcAlloc.LastValue > worstAlloc) worstAlloc = gcAlloc.LastValue;   // the biggest frame since the last label
        if (time < interval) return;

        label.SetText("Frame {0:2} ms\nBatches {1}\nGC {2} B in a frame", time / frames * 1000f, Batches(), worstAlloc);
        time = 0f;
        frames = 0;
        worstAlloc = 0;
    }
}
