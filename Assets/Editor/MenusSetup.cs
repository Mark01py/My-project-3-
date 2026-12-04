using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// menu principal com Controles e Creditos, "Reiniciar" no pause e introducao (objetivo + controles) na fase 1
public static class MenusSetup
{
    static readonly string[] CenasJogo =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    const string TextoControles =
        "W A S D  -  mover\n" +
        "Botão esquerdo do mouse  -  atacar com a garrafa\n" +
        "Espaço  -  usar a essência guardada (vida, velocidade ou força)\n" +
        "E  -  interagir (portas e elevadores)\n" +
        "Esc  -  pausar o jogo";

    const string TextoCreditos =
        "MERCADO ZOMBIE\n\n" +
        "Prova de Jogos Digitais - Faculdade de Nova Serrana (FANS)\n\n" +
        "Integrantes:\nPhilipe Augusto\nMarcos Augusto\n\n" +
        "Feito com Unity 6\n" +
        "Animações: Mixamo (Adobe)\n" +
        "Modelos 3D do cenário: material fornecido pela disciplina\n" +
        "Lista completa de assets e licenças: GDD do projeto";

    const string TextoIntroducao =
        "OBJETIVO\nDerrote todos os zumbis do mercado para avançar de fase.\n" +
        "Eles ouvem seus passos e golpes, e chamam os outros quando te veem.\n\n" +
        "CONTROLES\nW A S D mover   |   Mouse esquerdo atacar   |   Espaço usar essência   |   E interagir   |   Esc pausar\n\n" +
        "Pressione qualquer tecla para começar";

    public static void Aplicar()
    {
        MenuPrincipal();
        foreach (var c in CenasJogo) CenaDeJogo(c);
        AssetDatabase.SaveAssets();
    }

    // ---------- Menu principal ----------
    static void MenuPrincipal()
    {
        var cena = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var menu = Object.FindFirstObjectByType<MainMenu>();
        Canvas canvas = null;
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (c.name == "Canvas") canvas = c;

        var iniciar = canvas.transform.Find("BotaoIniciar").gameObject;
        var sair = canvas.transform.Find("BotaoSair").gameObject;
        var titulo = canvas.transform.Find("Mercado Zombie").GetComponent<TMP_Text>();

        // reorganiza a coluna de botoes (300x60, espacamento 90)
        Posicionar(iniciar, 140f);
        var controles = Clonar(sair, "BotaoControles", "Controles", 50f);
        var creditos = Clonar(sair, "BotaoCreditos", "Créditos", -40f);
        Posicionar(sair, -130f);

        Limpar(controles.GetComponent<Button>()); UnityEventTools.AddPersistentListener(controles.GetComponent<Button>().onClick, menu.MostrarControles);
        Limpar(creditos.GetComponent<Button>());  UnityEventTools.AddPersistentListener(creditos.GetComponent<Button>().onClick, menu.MostrarCreditos);

        var pControles = CriarPainel(canvas.transform, "PainelControles", "CONTROLES", TextoControles, titulo.font, sair, menu);
        var pCreditos = CriarPainel(canvas.transform, "PainelCreditos", "CRÉDITOS", TextoCreditos, titulo.font, sair, menu);
        var so = new SerializedObject(menu);
        so.FindProperty("painelControles").objectReferenceValue = pControles;
        so.FindProperty("painelCreditos").objectReferenceValue = pCreditos;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("MENU principal: botoes Iniciar, Controles, Creditos e Sair + 2 paineis");
    }

    // ---------- Fases ----------
    static void CenaDeJogo(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
        var inGame = Object.FindFirstObjectByType<InGameController>();
        var pauseMenu = inGame.pauseMenu.transform;

        if (pauseMenu.Find("Reiniciar") == null)
        {
            var continuar = pauseMenu.Find("Continuar").gameObject;
            var reiniciar = Object.Instantiate(continuar, pauseMenu);
            reiniciar.name = "Reiniciar";
            reiniciar.GetComponentInChildren<TMP_Text>().text = "Reiniciar";
            ((RectTransform)reiniciar.transform).anchoredPosition = new Vector2(0f, 0f);
            var btn = reiniciar.GetComponent<Button>();
            Limpar(btn);
            UnityEventTools.AddPersistentListener(btn.onClick, inGame.Restart);
        }

        // introducao so na fase 1
        if (caminho.EndsWith("Scene 1.unity"))
        {
            Canvas hud = null;
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (c.name == "Canvas") hud = c;
            if (hud.transform.Find("Introducao") == null)
            {
                var panel = CriarTextoCheio(hud.transform, "Introducao", "COMO JOGAR", TextoIntroducao, FonteDoJogo(hud));
                panel.SetActive(false);
                var ctrl = new GameObject("IntroController");
                ctrl.transform.SetParent(hud.transform, false);
                ctrl.AddComponent<IntroPanel>().painel = panel;
            }
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("MENU " + cena.name + ": Reiniciar no pause" + (caminho.EndsWith("Scene 1.unity") ? " + introducao" : ""));
    }

    // ---------- helpers ----------
    static TMP_FontAsset FonteDoJogo(Canvas c)
    {
        var t = c.GetComponentInChildren<TMP_Text>(true);
        return t != null ? t.font : TMP_Settings.defaultFontAsset;
    }

    static void Posicionar(GameObject go, float y)
    {
        ((RectTransform)go.transform).anchoredPosition = new Vector2(0f, y);
    }

    static GameObject Clonar(GameObject original, string nome, string texto, float y)
    {
        var novo = Object.Instantiate(original, original.transform.parent);
        novo.name = nome;
        novo.GetComponentInChildren<TMP_Text>().text = texto;
        Posicionar(novo, y);
        return novo;
    }

    static void Limpar(Button b)
    {
        for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--) UnityEventTools.RemovePersistentListener(b.onClick, i);
    }

    static GameObject CriarTextoCheio(Transform pai, string nome, string titulo, string corpo, TMP_FontAsset fonte)
    {
        var painel = new GameObject(nome, typeof(RectTransform), typeof(Image));
        painel.transform.SetParent(pai, false);
        var rt = (RectTransform)painel.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        painel.GetComponent<Image>().color = new Color(0.04f, 0.04f, 0.07f, nome == "Introducao" ? 0.94f : 1f); // paineis do menu opacos (senao os botoes aparecem por tras)

        Texto(painel.transform, "Titulo", titulo, fonte, 90, new Vector2(0, 330), new Vector2(1500, 130));
        Texto(painel.transform, "Corpo", corpo, TMP_Settings.defaultFontAsset, 40, new Vector2(0, 20), new Vector2(1500, 560));
        return painel;
    }

    static GameObject CriarPainel(Transform pai, string nome, string titulo, string corpo, TMP_FontAsset fonte, GameObject modeloBotao, MainMenu menu)
    {
        var painel = CriarTextoCheio(pai, nome, titulo, corpo, fonte);
        var voltar = Object.Instantiate(modeloBotao, painel.transform);
        voltar.name = "BotaoVoltar";
        voltar.GetComponentInChildren<TMP_Text>().text = "Voltar";
        Posicionar(voltar, -400f);
        var b = voltar.GetComponent<Button>();
        Limpar(b);
        UnityEventTools.AddPersistentListener(b.onClick, menu.FecharPaineis);
        painel.SetActive(false);
        return painel;
    }

    static void Texto(Transform pai, string nome, string texto, TMP_FontAsset fonte, float tamanho, Vector2 pos, Vector2 tam)
    {
        var go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto; t.font = fonte; t.fontSize = tamanho; t.color = Color.white;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = true;
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = tam;
    }
}
