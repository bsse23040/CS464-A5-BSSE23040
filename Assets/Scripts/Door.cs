using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The door. This script only decides WHEN: it writes one bool on the Animator Controller. HOW the door moves,
/// with its ease and its overshoot, lives in the two clips. The sounds are called by Animation Events in the
/// clips, so the latch and the thud happen on their own frames.
/// E opens it from within range. It closes by itself once the player has been out of range for the close delay.
/// </summary>
[RequireComponent(typeof(Animator))]
public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");   // hashed once, and a typo can only be here

    [SerializeField] float range = 3f;             // metres, along the floor
    [SerializeField] float closeDelay = 1.5f;      // long enough to walk through
    [SerializeField] AudioSource source;           // on the SFX group, 3D
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip shutClip;

    Animator animator;
    Transform player;
    float leftAt = -1f;                            // when the player left, or -1 while they are near
    bool wasNear;

    public bool IsOpen { get; private set; }

    void Awake() { animator = GetComponent<Animator>(); }

    void Start()
    {
        var controller = FindAnyObjectByType<PlayerController>();
        if (controller != null) player = controller.transform;
    }

    // every way of opening the door comes through here: the E key and the level intro
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (player == null || PauseMenu.IsPaused) return;

        Vector3 gap = player.position - transform.position;
        gap.y = 0f;
        bool near = gap.sqrMagnitude <= range * range;

        if (near && !wasNear && !IsOpen && GameManager.Instance != null) GameManager.Instance.ShowHint("Press E to open");
        wasNear = near;

        if (near && !IsOpen && Pressed()) SetOpen(true);

        if (!IsOpen) return;
        if (near) leftAt = -1f;
        else if (leftAt < 0f) leftAt = Time.time;
        else if (Time.time - leftAt >= closeDelay) SetOpen(false);
    }

    static bool Pressed()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) return true;
        return Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame;
    }

    // called by the Animation Events: "door-open" in Door_Open and "door-shut" in Door_Close
    public void DoorSound(string which)
    {
        source.PlayOneShot(which == "door-open" ? openClip : shutClip);
    }
}
