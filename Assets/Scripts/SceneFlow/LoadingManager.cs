using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public static LoadingManager instance;

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField, Range(0.05f, 5f)] private float _fadeDuration = 0.2f;

    [Header("Loading Animation")]
    [SerializeField] private Animator _animator;
    public AnimationClip[] AnimationClip;
    [SerializeField, Range(0f, 10f)] private float _minLoadingTime = 2f;

    public bool IsFading { get; private set; }
    private bool _isLoadingScene;

    private void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        gameObject.MakePersistent();

        _canvasGroup.alpha = 0f;
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _isLoadingScene = false;
        _canvasGroup.alpha = 1f;
        StartFade(fadeOut: false);
    }

    public void LoadSceneWithFade(string sceneName)
    {
        if (_isLoadingScene) return;
        _isLoadingScene = true;

        if (AnimationClip.Length > 0)
        {
            _animator.Play(AnimationClip[Random.Range(0, AnimationClip.Length)].name, 0, 0f);
        }

        StopAllCoroutines();
        StartCoroutine(FadeOutThenLoad(sceneName));
    }

    private IEnumerator FadeOutThenLoad(string sceneName)
    {
        yield return FadeRoutine(1f);
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        loading.allowSceneActivation = false;

        yield return new WaitForSecondsRealtime(_minLoadingTime);
        loading.allowSceneActivation = true;
    }

    public void StartFade(bool fadeOut)
    {
        if (_isLoadingScene) return;

        StopAllCoroutines();
        StartCoroutine(FadeRoutine(fadeOut ? 1f : 0f));
    }

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        IsFading = true;
        _canvasGroup.blocksRaycasts = true;

        float startAlpha = _canvasGroup.alpha;

        for (float time = 0f; time < _fadeDuration; time += Time.unscaledDeltaTime)
        {
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / _fadeDuration);
            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;
        _canvasGroup.blocksRaycasts = targetAlpha > 0f;
        IsFading = false;
    }
}