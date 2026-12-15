using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject storyPanel;
    public GameObject tutorialPanel;

    private void Awake()
    {
        Time.timeScale = 1f;
        ShowPanel(mainPanel);
    }

    public void ShowStory()
    {
        ShowPanel(storyPanel);
    }

    public void ShowTutorial()
    {
        ShowPanel(tutorialPanel);
    }

    public void BackToMain()
    {
        ShowPanel(mainPanel);
    }

    public void BackToStory()
    {
        ShowPanel(storyPanel);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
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

    private void ShowPanel(GameObject activePanel)
    {
        mainPanel.SetActive(activePanel == mainPanel);
        storyPanel.SetActive(activePanel == storyPanel);
        tutorialPanel.SetActive(activePanel == tutorialPanel);
    }
}
