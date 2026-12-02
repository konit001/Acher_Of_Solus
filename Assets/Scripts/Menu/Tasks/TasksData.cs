using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Reward
{
    public BaseItemData item;
    public int amount;
    public int Exp;
}

[CreateAssetMenu(fileName = "TasksData", menuName = "Tasks/TasksData")]
public class TasksData : ScriptableObject
{
    public string _name;
    public string _des;
    public List<Reward> rewards = new List<Reward>();
    
    public bool isActive;
    public bool isCompleted;

}
