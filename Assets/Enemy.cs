using UnityEngine;

public class Enemy : MonoBehaviour
{
    private bool isDead;

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnEnemyDefeated(transform.position);
        }

        Destroy(gameObject);
    }
}
