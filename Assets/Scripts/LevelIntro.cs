using System.Collections;
using UnityEngine;

/// <summary>
/// The first two seconds of a level. The sun comes up over 1.5 s and the door opens by itself at 0.9 s.
/// Both are coroutines, which do not hold up the frame, so the player can move the whole time.
/// </summary>
[RequireComponent(typeof(LevelLighting))]
public class LevelIntro : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] float sunSeconds = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;
    [SerializeField] Door[] doors;

    float target;

    void Start()
    {
        target = GetComponent<LevelLighting>().SunIntensity;     // set by LevelLighting in Awake
        StartCoroutine(SunUp());
        StartCoroutine(OpenDoors());
    }

    IEnumerator SunUp()
    {
        for (float t = 0f; t < sunSeconds; t += Time.deltaTime)
        {
            sun.intensity = Mathf.SmoothStep(0f, target, t / sunSeconds);
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoors()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        foreach (var door in doors) door.SetOpen(true);          // the same method the E key uses
    }
}
