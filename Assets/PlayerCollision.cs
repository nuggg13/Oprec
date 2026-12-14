using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    public Rigidbody2D rb;
    public float bounceForce = 8f;

    private bool isDead;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Enemy")) return;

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
        }
        else
        {
            isDead = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
