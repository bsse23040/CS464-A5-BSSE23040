using UnityEngine;

/// <summary>
/// A pickup that moves by arithmetic: a spin in degrees a second and a bob that is a sine. No clip, no Animator.
/// Each pickup in a row has its own phase, so they do not go up and down together.
/// Nothing here allocates.
/// </summary>
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;              // only the picture moves. The trigger stays where it is
    [SerializeField] float degreesPerSecond = 120f; // one turn every 3 seconds, at any frame rate
    [SerializeField] float bobHeight = 0.35f;       // in the visual's local units: the coin root is scaled by 0.4
    [SerializeField] float bobSpeed = 1.2f;         // bobs a second
    [SerializeField] float bobPhase = 0f;           // radians. Set on each pickup in a level

    Vector3 home;

    void Awake() { home = visual.localPosition; }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = new Vector3(home.x, home.y + bob, home.z);
    }
}
