using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private InputActionAsset inputActions;

    private InputAction toggleSettingsAction;
    private bool isOpen;
    private bool pausesGameplay;

    private void Awake()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        toggleSettingsAction = inputActions != null ? inputActions.FindAction("UI/ToggleSettings") : null;
        if (toggleSettingsAction == null) return;

        toggleSettingsAction.performed += ToggleFromInput;
        toggleSettingsAction.Enable();
    }

    private void OnDisable()
    {
        if (toggleSettingsAction != null)
        {
            toggleSettingsAction.performed -= ToggleFromInput;
            toggleSettingsAction.Disable();
            toggleSettingsAction = null;
        }

        if (isOpen && pausesGameplay) Time.timeScale = 1f;
    }

    private void Start()
    {
        float bgmVolume = PlayerPrefs.GetFloat("BgmVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgmVolume);
            bgmSlider.onValueChanged.AddListener(SetBgmVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfxVolume);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }

        SetBgmVolume(bgmVolume);
        SetSfxVolume(sfxVolume);
    }

    public void OpenSettings()
    {
        if (isOpen || settingsPanel == null || IsGameplayBlocked()) return;

        isOpen = true;
        pausesGameplay = LevelManager.Instance != null;
        settingsPanel.SetActive(true);

        if (pausesGameplay) Time.timeScale = 0f;
    }

    public void CloseSettings()
    {
        if (!isOpen) return;

        settingsPanel.SetActive(false);
        isOpen = false;
        PlayerPrefs.Save();

        if (pausesGameplay && (LevelManager.Instance == null || !LevelManager.Instance.IsPlayerUnavailable()))
        {
            Time.timeScale = 1f;
        }

        pausesGameplay = false;
    }

    private void ToggleFromInput(InputAction.CallbackContext context)
    {
        if (isOpen)
        {
            CloseSettings();
        }
        else if (LevelManager.Instance != null)
        {
            OpenSettings();
        }
    }

    private void SetBgmVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("BgmVolume", volume);

        if (BGMPlayer.Instance != null) BGMPlayer.Instance.SetVolume(volume);
    }

    private void SetSfxVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SfxVolume", volume);

        if (SFXPlayer.Instance != null) SFXPlayer.Instance.SetVolume(volume);
    }

    private bool IsGameplayBlocked()
    {
        return LevelManager.Instance != null && LevelManager.Instance.IsPlayerUnavailable();
    }
}
