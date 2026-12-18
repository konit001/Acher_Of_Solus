using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class TasksSlot : MonoBehaviour, IPointerClickHandler
{
    public TextMeshProUGUI NameText;
    private TasksData currentItem;
    [HideInInspector] public GameObject Item;
    [HideInInspector] public int slotIndex;
    public Action<TasksData> OnSelected;
    void Awake()
    {
        if (currentItem == null) Clear();
    }
    public void SetItem(TasksData task)
    {
        currentItem = task;

        if (NameText == null) return;
        NameText.color = Color.black;
        NameText.text = currentItem._name;
    }

    public void Clear()
    {
        currentItem = null;

        if (NameText == null) return;
        NameText.color = new Color(1, 1, 1, 0);
        NameText.text = "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem == null) return;

        // Left click
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnSelected?.Invoke(currentItem);
        }

    }
}
