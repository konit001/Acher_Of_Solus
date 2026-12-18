using UnityEngine;
using System.Collections;
using System;


public abstract class EventTrigger : MonoBehaviour, IInteractable
{
    public EventTrigger[] triggers;
    public bool needInteract;

    [Space(20)]
    public CanvasGroup group;
    public float TimeCooldown = 2f;

    [Space(20)]
    public EventTrigger eventAfterThis;




    public virtual void TriggerEvent(int order) { }

    public virtual void playEvent(GameObject other) { }

    public virtual void ExitEvent(GameObject other) { }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            triggers = GetComponents<EventTrigger>();
            if (triggers[0] != this) return;

            foreach (EventTrigger trigger in triggers)
            {
                if (!trigger.needInteract) trigger.playEvent(other.gameObject);
            }
        }
    }

    public void OnInteract(GameObject interactor)
    {
        triggers = GetComponents<EventTrigger>();

        foreach (EventTrigger trigger in triggers)
        {
            if (trigger.needInteract) trigger.playEvent(interactor);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            triggers = GetComponents<EventTrigger>();
            if (triggers[0] != this) return;

            foreach (EventTrigger trigger in triggers)
            {
                trigger.ExitEvent(other.gameObject);
            }
        }

    }

    public IEnumerator Show()
    {
        while (group.alpha < 1f)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.deltaTime / TimeCooldown);
            yield return null;
        }
    }

    public IEnumerator Hide()
    {
        while (group.alpha > 0f)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.deltaTime / TimeCooldown);
            yield return null;
        }
    }
}
