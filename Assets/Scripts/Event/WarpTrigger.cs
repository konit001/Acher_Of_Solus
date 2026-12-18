using System.Collections;
using UnityEngine;

public class WarpTrigger : EventTrigger
{

    public Transform Form;
    public Transform To;
    public bool CanReuse;
    public float cameraDelay = 2f;

    private Coroutine warpCoroutine;

    public override void playEvent(GameObject other)
    {
        if (warpCoroutine != null) return;
        warpCoroutine = StartCoroutine(warp());
    }

    public IEnumerator warp()
    {
        Transform playerTransform = playerControl.instance.transform;
        playerTransform.position = Form.position;

        LoadingManager.instance.StartFade(fadeOut: true);
        yield return new WaitWhile(() => LoadingManager.instance.IsFading);

        playerTransform.position = To.position;
        yield return new WaitForSecondsRealtime(cameraDelay);

        LoadingManager.instance.StartFade(fadeOut: false);
        yield return new WaitWhile(() => LoadingManager.instance.IsFading);

        warpCoroutine = null;

        if (eventAfterThis != null) eventAfterThis.playEvent(gameObject);

        if (!CanReuse)
        {
            Destroy(this);
        }
    }
}
