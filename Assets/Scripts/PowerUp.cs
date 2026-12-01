using UnityEngine;

/// <summary>
/// The speed power-up. The pickup does nothing itself except ask the player: the boost and its timer
/// run on the player, so destroying the pickup cannot stop them.
/// </summary>
public class PowerUp : MonoBehaviour
{
    [SerializeField] float multiplier = 1.6f;
    [SerializeField] float duration = 5f;        // seconds
    [SerializeField] AudioClip pickupClip;
    [SerializeField] GameObject burst;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        other.GetComponent<PlayerController>().BoostSpeed(multiplier, duration);
        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(pickupClip);
        if (burst != null) Instantiate(burst, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
