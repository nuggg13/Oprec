using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public GameObject keyPrefab;
    public float keySpawnOffsetY = 0.5f;

    public bool hasKey { get; private set; }

    private int remainingEnemies;
    private bool keySpawned;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        remainingEnemies = FindObjectsOfType<Enemy>().Length;
    }

    public void OnEnemyDefeated(Vector3 enemyPosition)
    {
        remainingEnemies--;

        if (remainingEnemies <= 0 && !keySpawned && keyPrefab != null)
        {
            keySpawned = true;
            Instantiate(keyPrefab, enemyPosition + Vector3.up * keySpawnOffsetY, Quaternion.identity);
        }
    }

    public void CollectKey()
    {
        hasKey = true;
    }
}
