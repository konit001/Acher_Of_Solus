using UnityEngine;
using System.Collections;

public class tutorialTrigger : EventTrigger
{
    public GameObject tutorialLayout;
    public GameObject tutorialUi;
    private GameObject spawnedUi;
    public CanvasGroup group;
    public bool IsActive = false;
    public float _Timer = 0f;
    public float TimeCooldown = 2f;
    public float TimeToDelete = 120f;

    private Coroutine timerCoroutine;
    private Coroutine showCoroutine;
    private Coroutine hideCoroutine;

    void Awake()
    {
        group.alpha = 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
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
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (showCoroutine != null) StopCoroutine(showCoroutine);

            IsActive = false;
            hideCoroutine = StartCoroutine(Hide());
            timerCoroutine = StartCoroutine(Timer());
        }
    }

    IEnumerator Show()
    {
        while (group.alpha < 1f)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.deltaTime / TimeCooldown);
            yield return null;
        }
    }

    IEnumerator Hide()
    {
        while (group.alpha > 0f)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.deltaTime / TimeCooldown);
            yield return null;
        }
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
}