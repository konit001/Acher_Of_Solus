using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections;

public class StartGameSceneController : MonoBehaviour
{
    // เปลี่ยนจาก GameObject เป็น Button 
    [SerializeField] private Button startButton;
    [SerializeField] private Button galleryButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button exitButton;

    void Start()
    {
        if (startButton != null) startButton.onClick.AddListener(OnStartGameClicked);
        if (galleryButton != null) galleryButton.onClick.AddListener(OnGalleryClicked);
        if (settingButton != null) settingButton.onClick.AddListener(OnSettingClicked);
        if (exitButton != null) exitButton.onClick.AddListener(OnExitClicked);
    }

    // ฟังก์ชันเมื่อกดปุ่ม Start
    public void OnStartGameClicked()
    {
        StartCoroutine(TransitionToGameScene());
    }

    private IEnumerator TransitionToGameScene()
    {
        if (FadeManager.instance != null)
        {
            FadeManager.instance.LoadSceneWithFade("1-1");
            yield break;
        }
    }

    // ฟังก์ชันเมื่อกดปุ่ม Gallery
    public void OnGalleryClicked()
    {
        Debug.Log("เปิดหน้า Gallery");
        // เดี๋ยวค่อยมาใส่โค้ดเปิดปิดหน้าต่างแกลลอรี่
    }

    // ฟังก์ชันเมื่อกดปุ่ม Setting
    public void OnSettingClicked()
    {
        Debug.Log("เปิดหน้า Setting");
        // เดี๋ยวค่อยมาใส่โค้ดเปิดปิดหน้าต่างตั้งค่า
    }

    // ฟังก์ชันเมื่อกดปุ่ม Exit
    public void OnExitClicked()
    {
        Debug.Log("ออกจากการเล่นเกม");
        Application.Quit(); // คำสั่งนี้จะทำงานตอน Build ออกมาเล่นจริง (ตอนเทสใน Unity Editor จะไม่เห็นผล)
    }
}