using UnityEngine;

/// <summary>
/// A coin. The collider on the prefab has Is Trigger ticked, so the player walks through it
/// and OnTriggerEnter fires (the player's Rigidbody is what makes that happen).
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] AudioClip pickupClip;

    Transform self;                                   // asked for once

    void Awake() => self = transform;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;          // tags are case-sensitive: the built-in Player tag
        GameManager.Instance.AddScore(value);             // the coin never touches the score itself
        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(pickupClip);   // the SfxPlayer is not destroyed with the coin
        if (BurstPool.Instance != null) BurstPool.Instance.Play(self.position);   // a burst from the pool, nothing new
        gameObject.SetActive(false);                      // switched off, not destroyed: nothing to collect
    }
}
