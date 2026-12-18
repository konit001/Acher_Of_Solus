using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using Player.Input;
using UI.Input;

public class PauseController : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("ลาก GameObject ที่เป็นตัวกรอบหน้าต่าง Pause ทั้งหมดมาใส่ช่องนี้")]
    [SerializeField] private GameObject pauseMenuPanel;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitToMenuButton;
    [SerializeField] private Button TestScenceButton;

    [Header("Map")]
    [SerializeField] private GameObject areaMap;

    private bool isPaused = false;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (exitToMenuButton != null) exitToMenuButton.onClick.AddListener(OnExitToMenuClicked);
    }

    void Update()
    {
        if (uiInput.instance.EscapeInput)
        {
            if (MenuPanelController.instance.IsPanelOpen)
            {
                // Esc backs out of the area map first, then closes the menu
                if (areaMap != null && areaMap.activeInHierarchy)
                    MenuBarController.instance.OpenPage((int)UiPanelType.Map);
                else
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
        Debug.Log("เปิดหน้า Settings");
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