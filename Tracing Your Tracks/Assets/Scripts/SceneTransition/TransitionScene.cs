using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionScene : MonoBehaviour
{
    public static TransitionScene Instance;

    [SerializeField] private RectTransform transitionContainer;
    [SerializeField] private float transitionDuration = 1f;
    [SerializeField] private float openingScale = 5f;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isTransitioning = false;
        StartCoroutine(ScaleTransition(openingScale));
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning)
        {
            return;
        }

        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator ScaleTransition(float targetScale)
    {
        Vector3 startingScale = transitionContainer.localScale;
        Vector3 endingScale = new Vector3(targetScale, targetScale, 1f);
        float time = 0f;

        while (time < transitionDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / transitionDuration);
            transitionContainer.localScale = Vector3.Lerp(startingScale, endingScale, t);
            yield return null;
        }

        transitionContainer.localScale = endingScale;
    }

    private IEnumerator TransitionRoutine (string sceneName)
    {
        isTransitioning = true;
        yield return StartCoroutine(ScaleTransition(0.001f));

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
