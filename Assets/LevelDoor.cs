using System.Collections;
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
        if (LevelManager.Instance == null || !LevelManager.Instance.CanOpenDoor()) return;

        if (!LevelManager.Instance.hasKey)
        {
            Debug.Log("Pintu terkunci! Kalahkan semua musuh dan ambil Key terlebih dahulu.");
            return;
        }

        if (!LevelManager.Instance.CompleteLevel()) return;
        opened = true;

        if (victoryPanel != null)
        {
            if (BGMPlayer.Instance != null) BGMPlayer.Instance.StopMusic();
            if (SFXPlayer.Instance != null) SFXPlayer.Instance.PlayVictory();
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        StartCoroutine(OpenDoorAndLoadNextScene());
    }

    private IEnumerator OpenDoorAndLoadNextScene()
    {
        float delay = SFXPlayer.Instance != null ? SFXPlayer.Instance.PlayDoorOpen() : 0f;
        yield return new WaitForSecondsRealtime(delay);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f;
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
        if (BGMPlayer.Instance != null) BGMPlayer.Instance.PlayMusic();
        SceneManager.LoadScene("SampleScene");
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
