using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public Image black;
    public float duration = 0.5f;
    static SceneFader instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(Fade(1f, 0f));
    }
    
    public static void Load(string sceneName)
    {
        instance.StartCoroutine(instance.FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(0f, 1f);
        SceneManager.LoadScene(sceneName);
    }
    public static void Play(System.Action onBlack)
    {
        instance.StartCoroutine(instance.FadeAndDo(onBlack));
    }

    IEnumerator FadeAndDo(System.Action onBlack)
    {
        yield return Fade(0f, 1f);
        onBlack();
        yield return Fade(1f, 0f);
    }

    IEnumerator Fade (float from, float to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            black.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t/ duration));
            yield return null;
        }
    }
    
}
