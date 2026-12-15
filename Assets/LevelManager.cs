using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public GameObject keyPrefab;
    public float keySpawnOffsetY = 0.5f;

    public bool hasKey { get; private set; }

    private int remainingEnemies;
    private bool keySpawned;
    private bool playerDying;
    private bool levelComplete;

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
        if (playerDying || levelComplete) return;
        remainingEnemies--;

        if (remainingEnemies <= 0 && !keySpawned && keyPrefab != null)
        {
            keySpawned = true;
            Instantiate(keyPrefab, enemyPosition + Vector3.up * keySpawnOffsetY, Quaternion.identity);
        }
    }

    public void CollectKey()
    {
        if (playerDying || levelComplete) return;
        hasKey = true;
    }

    public bool IsPlayerUnavailable()
    {
        return playerDying || levelComplete;
    }

    public bool CanOpenDoor()
    {
        return !playerDying && !levelComplete;
    }

    public void PlayerDied(PlayerCollision player)
    {
        if (playerDying || levelComplete) return;

        playerDying = true;
        StartCoroutine(PlayDeathAndReload(player));
    }

    public bool CompleteLevel()
    {
        if (playerDying || levelComplete) return false;

        levelComplete = true;
        return true;
    }

    private IEnumerator PlayDeathAndReload(PlayerCollision player)
    {
        player.PlayDeathEffect();
        float clipLength = SFXPlayer.Instance != null ? SFXPlayer.Instance.PlayPlayerDeath() : 0f;
        yield return new WaitForSecondsRealtime(clipLength);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
