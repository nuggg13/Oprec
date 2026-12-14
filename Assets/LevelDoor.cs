using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelDoor : MonoBehaviour
{
    [Header("Isi hanya di Level Terakhir (Level 3)")]
    public GameObject victoryPanel;

    private bool opened;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !other.CompareTag("Player")) return;

        if (LevelManager.Instance == null || !LevelManager.Instance.hasKey)
        {
            Debug.Log("Pintu terkunci! Kalahkan semua musuh dan ambil Key terlebih dahulu.");
            return;
        }

        opened = true;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("Level selesai! Tambahkan scene berikutnya ke Build Settings untuk lanjut.");
        }
    }

    public void RestartFromFirstLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
