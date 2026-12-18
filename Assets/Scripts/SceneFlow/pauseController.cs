using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using Player.Input;
using UI.Input;

public class PauseController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject pauseMenuPanel;

    [Header("Buttons")]
    [SerializeField] private Button ContinueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitToMenuButton;
    [SerializeField] private OptionController optionController;

    private bool isPaused = false;

    void Awake()
    {
        optionController = FindAnyObjectByType<OptionController>();
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (ContinueButton != null) ContinueButton.onClick.AddListener(OnResumeClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (exitToMenuButton != null) exitToMenuButton.onClick.AddListener(OnExitToMenuClicked);
    }

    void Update()
    {
        if (uiInput.instance.EscapeInput)
        {
            if (MenuPanelController.instance.IsPanelOpen)
            {
                MenuPanelController.instance.CloseAll();
                return;
            }

            if (isPaused) OnResumeClicked();
            else PauseGame();
        }
    }

    private void PauseGame()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void OnResumeClicked()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void OnSettingsClicked()
    {
        optionController.Open();
    }

    public void OnExitToMenuClicked()
    {
        OnResumeClicked();

        if (LoadingManager.instance != null)
            LoadingManager.instance.LoadSceneWithFade("StartGame");
        else
            SceneManager.LoadScene("StartGame");
    }

}