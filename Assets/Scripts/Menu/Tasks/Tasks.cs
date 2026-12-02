using UnityEngine;
using System.Collections.Generic;
using NaughtyAttributes;

public class Tasks : MonoBehaviour
{
    public string taskName;
    public string taskDescription;
    [ReadOnly] public List<TasksData> AllTasks = new List<TasksData>();
    [ReadOnly] public List<TasksData> ActiveTasks = new List<TasksData>();


    public void addTask(TasksData task)
    {
        ActiveTasks.Add(task);
        
    }
}
