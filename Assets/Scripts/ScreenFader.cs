using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Transicao entre telas: escurece, troca de cena e clareia. Fica ativo entre as cenas (DontDestroyOnLoad)
// e cria a si mesmo na primeira vez que e usado. Usa tempo "sem escala", entao funciona mesmo com o jogo pausado.
public class ScreenFader : MonoBehaviour
{
    private static ScreenFader instance;

    public float fadeOut = 0.35f;
    public float fadeIn = 0.45f;

    private Image tela;
    private bool carregando;

    static ScreenFader Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("ScreenFader");
                instance = go.AddComponent<ScreenFader>();
            }
            return instance;
        }
    }

    // substitui SceneManager.LoadScene(nome) com fade
    public static void Carregar(string cena)
    {
        Instance.Iniciar(cena);
    }

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        var canvasGo = new GameObject("FadeCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        var imgGo = new GameObject("Preto", typeof(RectTransform), typeof(Image));
        imgGo.transform.SetParent(canvasGo.transform, false);
        tela = imgGo.GetComponent<Image>();
        tela.color = new Color(0f, 0f, 0f, 0f);
        tela.raycastTarget = false;
        var rt = (RectTransform)imgGo.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;

        SceneManager.sceneLoaded += AoCarregar;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= AoCarregar;
    }

    void Iniciar(string cena)
    {
        if (carregando) return;
        StartCoroutine(Trocar(cena));
    }

    IEnumerator Trocar(string cena)
    {
        carregando = true;
        yield return Fade(0f, 1f, fadeOut);
        SceneManager.LoadScene(cena);
    }

    // toda cena nova (inclusive a primeira) abre com fade-in
    void AoCarregar(Scene cena, LoadSceneMode modo)
    {
        carregando = false;
        StopAllCoroutines();
        StartCoroutine(Fade(1f, 0f, fadeIn));
    }

    IEnumerator Fade(float de, float para, float duracao)
    {
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;
            Set(Mathf.Lerp(de, para, t / duracao));
            yield return null;
        }
        Set(para);
    }

    void Set(float a)
    {
        var c = tela.color; c.a = a; tela.color = c;
    }
}
