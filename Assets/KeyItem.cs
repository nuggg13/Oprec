using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public float pickupDelay = 0.5f;

    private float timer;
    private bool canPickUp;
    private bool collected;

    private void Update()
    {
        if (canPickUp) return;

        timer += Time.deltaTime;
        if (timer >= pickupDelay)
        {
            canPickUp = true;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!canPickUp || collected || !other.CompareTag("Player")) return;
        if (LevelManager.Instance != null && LevelManager.Instance.IsPlayerUnavailable()) return;

        collected = true;
        if (SFXPlayer.Instance != null) SFXPlayer.Instance.PlayKeyPickup();

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CollectKey();
        }

        Destroy(gameObject);
    }
}
