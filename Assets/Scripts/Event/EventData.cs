using System.Collections;
using UnityEngine;

public abstract class EventData : ScriptableObject
{
    public virtual IEnumerator playEvent(EventTrigger trigger)
    {
        yield break;
    }

    public virtual IEnumerator ExitEvent(EventTrigger trigger)
    {
        yield break;
    }
}
