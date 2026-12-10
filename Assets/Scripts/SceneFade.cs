using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFade : MonoBehaviour
{
    public static SceneFade Instance { get; private set; }

    [Header("Fade")]
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private float _fadeDuration = 0.6f;

    private bool _transitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _fadeGroup.alpha = 0f;
        _fadeGroup.blocksRaycasts = false;
        _fadeGroup.interactable = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void GoToScene(string sceneName)
    {
        if (_transitioning)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"Scene '{sceneName}' is not available. " +
                "Check the Build Profiles Scene List.",
                this);
            return;
        }

        StartCoroutine(Transition(sceneName));
    }

    private IEnumerator Transition(string sceneName)
    {
        _transitioning = true;
        _fadeGroup.blocksRaycasts = true;

        // Cover the current scene with black.
        yield return FadeTo(1f);

        // Keep the screen black until the next scene loads.
        yield return SceneManager.LoadSceneAsync(sceneName);

        // Give the new scene one frame to initialize.
        yield return null;

        // Reveal the new scene.
        yield return FadeTo(0f);

        _fadeGroup.blocksRaycasts = false;
        _transitioning = false;
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = _fadeGroup.alpha;

        if (_fadeDuration <= 0f)
        {
            _fadeGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            _fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / _fadeDuration));

            yield return null;
        }

        _fadeGroup.alpha = targetAlpha;
    }
}