using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCollision : MonoBehaviour
{
    public Rigidbody2D rb;
    public float bounceForce = 8f;
    public float deathBounceForce = 4f;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((LevelManager.Instance != null && LevelManager.Instance.IsPlayerUnavailable()) || !collision.gameObject.CompareTag("Enemy")) return;

        bool hitFromTop = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                hitFromTop = true;
                break;
            }
        }

        if (hitFromTop)
        {
            rb.velocity = new Vector2(rb.velocity.x, bounceForce);
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Die();
            }
            else
            {
                Destroy(collision.gameObject);
            }

            if (SFXPlayer.Instance != null) SFXPlayer.Instance.PlayEnemyDefeat();
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.PlayerDied(this);
        }
    }

    public void PlayDeathEffect()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        if (playerInput != null) playerInput.enabled = false;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        foreach (Collider2D playerCollider in GetComponentsInChildren<Collider2D>(true))
        {
            playerCollider.enabled = false;
        }

        if (rb != null) rb.velocity = new Vector2(0f, deathBounceForce);

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.color = Color.red;
    }
}
