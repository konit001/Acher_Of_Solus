using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections;

public class StartGameSceneController : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private GameObject slotPanel;
    [SerializeField] private OptionController optionController;


    void Start()
    {
        if (startButton != null) startButton.onClick.AddListener(OnStartGameClicked);
        if (settingButton != null) settingButton.onClick.AddListener(OnSettingClicked);
        if (exitButton != null) exitButton.onClick.AddListener(OnExitClicked);
        slotPanel.SetActive(false);
    }

    public void OnStartGameClicked()
    {
        slotPanel.SetActive(true);
    }

    private IEnumerator TransitionToGameScene()
    {
        if (LoadingManager.instance != null)
        {
            LoadingManager.instance.LoadSceneWithFade("1-1");
            yield break;
        }
    }

    public void OnSettingClicked()
    {
        optionController.Open();
    }

    // ฟังก์ชันเมื่อกดปุ่ม Exit
    public void OnExitClicked()
    {
        Application.Quit();
    }
}