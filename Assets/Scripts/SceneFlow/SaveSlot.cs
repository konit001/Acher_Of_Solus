using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using TMPro;

public class SaveSlot : MonoBehaviour, IPointerClickHandler
{
    public int SlotNumber = 1;
    public Color SaveLookOut = Color.white;
    public Color NonSaveLookOut = Color.gray;
    public Button DeleteIcon;
    public Button AddButton;
    public bool IsSave;
    public bool IsLoading = false;
    [Header("Info")]
    public GameObject Info;
    public TMP_Text TimeText;
    public TMP_Text SceneNameText;


    void Start()
    {
        DeleteIcon.onClick.AddListener(DeleteSave);
        AddButton.onClick.AddListener(CreateSave);
        Refresh();
    }

    private void Refresh()
    {
        string path = GameSaver.PathOf(SlotNumber);
        IsSave = File.Exists(path);

        GetComponent<Image>().color = IsSave ? SaveLookOut : NonSaveLookOut;
        DeleteIcon.gameObject.SetActive(IsSave);
        AddButton.gameObject.SetActive(!IsSave);
        Info.SetActive(IsSave);

        if (!IsSave) return;

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        TimeSpan playTime = TimeSpan.FromSeconds(data.P_PlayTime);

        TimeText.text = $"{(int)playTime.TotalHours}h {playTime.Minutes:00}m";
        SceneNameText.text = data.P_Scene;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (IsSave) LoadSave();
        else CreateSave();
    }

    // If it Save / Load save
    public void LoadSave()
    {
        if (IsLoading) return;
        IsLoading = true;
        GameSaver.CurrentSlot = SlotNumber;
        GameSaver.LoadRequested = true;

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(GameSaver.PathOf(SlotNumber)));
        LoadingManager.instance.LoadSceneWithFade(string.IsNullOrEmpty(data.P_Scene) ? "1-1" : data.P_Scene);
    }

    // Create New Save Data
    public void CreateSave()
    {
        GameSaver.CurrentSlot = SlotNumber;
        GameSaver.LoadRequested = false;
        AddButton.gameObject.SetActive(false);

        LoadingManager.instance.LoadSceneWithFade("1-1");
    }

    // Delete Save Data
    public void DeleteSave()
    {
        File.Delete(GameSaver.PathOf(SlotNumber));
        Refresh();
    }
}