using TMPro;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// Three lines on the HUD of a development build: the frame time, the Batches count and the bytes allocated.
/// They are the same counters the Profiler shows. The text changes four times a second, and it is written with
/// TMP's number formatting, which does not make a new string, so the overlay does not add to what it measures.
/// In a release build it switches itself off.
/// </summary>
public class FrameStats : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text label;
    [SerializeField] float interval = 0.25f;

    ProfilerRecorder batches;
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
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        time += Time.unscaledDeltaTime;
        frames++;
        if (gcAlloc.LastValue > worstAlloc) worstAlloc = gcAlloc.LastValue;   // the biggest frame since the last label
        if (time < interval) return;

        label.SetText("Frame {0:2} ms\nBatches {1}\nGC {2} B in a frame", time / frames * 1000f, batches.LastValue, worstAlloc);
        time = 0f;
        frames = 0;
        worstAlloc = 0;
    }
}
