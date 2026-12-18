using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverController : MonoBehaviour
{
    public static GameOverController instance;

    public const string GameOverSceneName = "GameOver";
    public static string lastLevelName = "1-1";

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitToMenuButton;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
        if (exitToMenuButton != null) exitToMenuButton.onClick.AddListener(OnExitToMenuClicked);
    }

    public static void ShowGameOver()
    {
        lastLevelName = SceneManager.GetActiveScene().name;
        TransitionToScene(GameOverSceneName);
    }

    public void OnRestartClicked()
    {
        TransitionToScene(lastLevelName);
    }

    public void OnExitToMenuClicked()
    {
        TransitionToScene("StartGame");
    }

    private static void TransitionToScene(string sceneName)
    {
        Time.timeScale = 1f;

        if (LoadingManager.instance != null)
        {
            LoadingManager.instance.LoadSceneWithFade(sceneName);
            return;
        }
        SceneManager.LoadScene(sceneName);
    }
}