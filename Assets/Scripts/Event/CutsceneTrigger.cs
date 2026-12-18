using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Video;

[System.Serializable]
public class animateOrder
{
    public VideoPlayer clip;
    public PlayableAsset timeline;
    public int order;
    public bool IsPlaying;

}
public class CutsceneTrigger : EventTrigger
{
    public PlayableDirector director;
    public GameObject TriggerZone;
    public GameObject[] Environment;
    public GameObject[] breaking;
    public animateOrder[] animateOrder;

    private Coroutine cutsceneCoroutine;

    public override void playEvent(GameObject other)
    {
        if (cutsceneCoroutine != null) return;

        cutsceneCoroutine = StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        foreach (GameObject item in Environment)
        {
            item.SetActive(false);
        }

        foreach (GameObject item in breaking)
        {
            item.SetActive(false);
        }

        foreach (animateOrder video in animateOrder.OrderBy(a => a.order))
        {
            if (video.timeline != null)
            {
                video.IsPlaying = true;
                director.Play(video.timeline);
                yield return new WaitForSeconds((float)video.timeline.duration);

                director.Stop();
                video.IsPlaying = false;
            }

            else if (video.clip != null)
            {
                video.clip.gameObject.SetActive(true);
                video.clip.Prepare();
                yield return new WaitUntil(() => video.clip.isPrepared);

                video.IsPlaying = true;
                video.clip.Play();
                yield return new WaitForSeconds((float)video.clip.length);

                video.clip.Stop();
                video.IsPlaying = false;
                video.clip.gameObject.SetActive(false);
            }
        }

        foreach (GameObject item in Environment)
        {
            item.SetActive(true);
        }

        foreach (GameObject item in breaking)
        {
            Destroy(item);
        }

        if (eventAfterThis != null) eventAfterThis.playEvent(gameObject);
    }
}
