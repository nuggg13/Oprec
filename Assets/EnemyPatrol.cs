using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 2f;

    [Header("Patrol Detection")]
    public Transform groundCheck;
    public float groundCheckDistance = 0.3f;
    public Transform wallCheck;
    public float wallCheckDistance = 0.2f;
    public LayerMask groundLayer;

    private bool movingRight = true;

    private void FixedUpdate()
    {
        float direction = movingRight ? 1f : -1f;
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        bool isGroundedAhead = groundCheck == null || Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        bool hitWall = wallCheck != null && Physics2D.Raycast(wallCheck.position, Vector2.right * direction, wallCheckDistance, groundLayer);

        if ((!isGroundedAhead && Mathf.Abs(rb.velocity.y) < 0.05f) || hitWall)
        {
            Flip();
        }
    }

    private void Flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }

        if (wallCheck != null)
        {
            float direction = movingRight ? 1f : -1f;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * direction * wallCheckDistance);
        }
    }
}
