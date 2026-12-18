using UnityEngine;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine.UI;
using TMPro;

public class Tasks : MonoBehaviour
{
    [ReadOnly] public List<TasksData> AllTasks = new List<TasksData>();
    [ReadOnly] public List<TasksData> ActiveTasks = new List<TasksData>();
    private Dictionary<TasksData, TasksSlot> slots = new Dictionary<TasksData, TasksSlot>();


    [Header("Selected Item")]
    public TextMeshProUGUI _Name;
    public TextMeshProUGUI _DesName;
    public TasksData _Object; // What Item is Select 

    [Space(20)]
    public RectTransform _TasksLayout;
    [SerializeField] private GameObject SlotPrefab;
    public event System.Action OnChanged;

    public void addTask(TasksData task)
    {
        if (ActiveTasks.Contains(task)) return;

        ActiveTasks.Add(task);
        CreateTasksSlot(task);
        OnChanged?.Invoke();
    }

    public void RemoveTask(TasksData task)
    {
        if (!slots.ContainsKey(task)) return;

        ActiveTasks.Remove(task);
        Destroy(slots[task].gameObject);
        slots.Remove(task);
        OnChanged?.Invoke();
    }

    private void CreateTasksSlot(TasksData task)
    {
        GameObject slotObject = Instantiate(SlotPrefab, _TasksLayout);
        TasksSlot slot = slotObject.GetComponent<TasksSlot>();
        slot.OnSelected = ShowData;
        slot.SetItem(task);
        slots[task] = slot;
    }

    public void ShowData(TasksData task)
    {
        this._Object = task;
        this._Name.text = task._name;
        this._DesName.text = task._des;
    }
}
