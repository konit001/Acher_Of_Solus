using UnityEngine;
using System.Collections;

public class tutorialTrigger : EventTrigger
{
    public GameObject tutorialLayout;
    public GameObject tutorialUi;
    private GameObject spawnedUi;
    public bool IsActive = false;
    public float _Timer = 0f;
    public float TimeToDelete = 120f;

    private Coroutine timerCoroutine;
    private Coroutine showCoroutine;
    private Coroutine hideCoroutine;

    void Awake()
    {
        group.alpha = 0;
    }

    IEnumerator Timer()
    {
        while (_Timer < TimeToDelete)
        {
            _Timer += Time.deltaTime;
            yield return null;
        }

        Destroy(spawnedUi);
        Destroy(this.gameObject);
    }

    public override void playEvent(GameObject other)
    {
        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        if (hideCoroutine != null) StopCoroutine(hideCoroutine);

        _Timer = 0f;
        IsActive = true;
        if (spawnedUi == null)
        {
            spawnedUi = Instantiate(tutorialUi, tutorialLayout.transform.position, Quaternion.identity, tutorialLayout.transform);
        }
        showCoroutine = StartCoroutine(Show());
    }

    public override void ExitEvent(GameObject other)
    {
        if (!IsActive) return;
        if (showCoroutine != null) StopCoroutine(showCoroutine);

        IsActive = false;
        hideCoroutine = StartCoroutine(Hide());
        timerCoroutine = StartCoroutine(Timer());

        if (eventAfterThis != null) eventAfterThis.playEvent(gameObject);
    }
}