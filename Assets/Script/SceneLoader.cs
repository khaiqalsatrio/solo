using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class SceneLoader : MonoBehaviour
{
    static SceneLoader instance;
    CanvasGroup fade;
    bool loading;
    const float FadeTime = 0.4f;
    // Dibuat otomatis sebelum scene pertama dimuat, jadi tidak perlu dipasang manual
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        var go = new GameObject("SceneLoader");
        instance = go.AddComponent<SceneLoader>();
        DontDestroyOnLoad(go);
    }
    void Awake()
    {
        var canvasGO = new GameObject("FadeCanvas");
        canvasGO.transform.SetParent(transform);
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        canvasGO.AddComponent<GraphicRaycaster>();
        fade = canvasGO.AddComponent<CanvasGroup>();
        var imgGO = new GameObject("Black");
        imgGO.transform.SetParent(canvasGO.transform, false);
        var img = imgGO.AddComponent<Image>();
        img.color = Color.black;
        img.rectTransform.anchorMin = Vector2.zero;
        img.rectTransform.anchorMax = Vector2.one;
        img.rectTransform.offsetMin = Vector2.zero;
        img.rectTransform.offsetMax = Vector2.zero;
        fade.alpha = 0f;
        fade.blocksRaycasts = false;
    }
    public static void Load(string sceneName)
    {
        if (instance == null || instance.loading) return;
        instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }
    IEnumerator LoadRoutine(string sceneName)
    {
        loading = true;
        fade.blocksRaycasts = true;
        yield return Fade(0f, 1f);
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;
        yield return Fade(1f, 0f);
        fade.blocksRaycasts = false;
        loading = false;
    }
    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < FadeTime)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(from, to, t / FadeTime);
            yield return null;
        }
        fade.alpha = to;
    }
}