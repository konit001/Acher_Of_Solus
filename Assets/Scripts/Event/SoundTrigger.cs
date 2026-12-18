using UnityEngine;

public class SoundTrigger : EventTrigger
{
    public string soundName;
    public bool isMusic;
    public bool playOnce;

    public override void playEvent(GameObject other)
    {
        if (isMusic) audioManager.Instance.PlayeMusic(soundName);
        else audioManager.Instance.PlayeSFX(soundName);

        if (eventAfterThis != null) eventAfterThis.playEvent(gameObject);

        if (playOnce) Destroy(this);
    }
}