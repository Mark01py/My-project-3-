using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Tela de abertura: mostra o logo da FANS com fade e segue para o menu principal.
// Qualquer tecla ou clique pula a abertura.
[RequireComponent(typeof(CanvasGroup))]
public class SplashScreen : MonoBehaviour
{
    public string nextScene = "MainMenu";
    public float fadeIn = 0.8f;
    public float hold = 1.6f;
    public float fadeOut = 0.8f;

    private CanvasGroup group;
    private bool skip;

    void Start()
    {
        Time.timeScale = 1f;
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        StartCoroutine(Play());
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) skip = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) skip = true;
    }

    IEnumerator Play()
    {
        yield return Fade(0f, 1f, fadeIn);
        float t = 0f;
        while (t < hold && !skip) { t += Time.deltaTime; yield return null; }
        yield return Fade(1f, 0f, fadeOut);
        SceneManager.LoadScene(nextScene);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration && !skip)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }
}
