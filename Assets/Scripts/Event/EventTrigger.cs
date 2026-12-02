using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
public class EventOrder
{
    public List<EventTrigger> Events;
    public int Order;
}
public class EventTrigger : MonoBehaviour
{
    public List<EventOrder> eventOrders;

    public void TriggerEvent(int order)
    {

    }

    public void playEvent()
    {

    }

    public void ExitEvent()
    {

    }
}
