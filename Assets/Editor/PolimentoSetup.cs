using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// polimento: efeitos de particulas (Impacto e Coleta, usados pelo pool) e flash vermelho de dano na tela
public static class PolimentoSetup
{
    const string Pasta = "Assets/Resources/Efeitos/";
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        Directory.CreateDirectory(Pasta);
        AssetDatabase.Refresh();
        CriarEfeito("Impacto", new Color(0.75f, 0.1f, 0.15f), 28, 4.5f, 0.55f, 0.18f, 1.2f);
        CriarEfeito("Coleta", new Color(0.4f, 1f, 0.5f), 18, 2.5f, 0.8f, 0.12f, -0.4f);
        foreach (var c in Cenas) AjustarCena(c);
        AssetDatabase.SaveAssets();
    }

    static void CriarEfeito(string nome, Color cor, int particulas, float velocidade, float vida, float tamanho, float gravidade)
    {
        string caminho = Pasta + nome + ".prefab";
        var go = new GameObject(nome);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 0.5f;
        main.startLifetime = vida;
        main.startSpeed = velocidade;
        main.startSize = tamanho;
        main.startColor = cor;
        main.gravityModifier = gravidade;
        main.maxParticles = 64;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)particulas) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.25f;

        var cl = ps.colorOverLifetime;
        cl.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        cl.color = grad;

        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        var rend = go.GetComponent<ParticleSystemRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        var mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        AssetDatabase.CreateAsset(mat, "Assets/Materials/Mecanicas/Particula_" + nome + ".mat");
        rend.sharedMaterial = mat;

        PrefabUtility.SaveAsPrefabAsset(go, caminho);
        Object.DestroyImmediate(go);
        Debug.Log("POL efeito criado: " + caminho);
    }

    static void AjustarCena(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

        Canvas hud = null;
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.name == "Canvas") hud = c;

        if (hud != null && hud.transform.Find("FlashDano") == null)
        {
            var go = new GameObject("FlashDano", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(hud.transform, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = new Color(0.85f, 0.05f, 0.05f, 0f);
            go.AddComponent<DamageFlash>();
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("POL " + cena.name + ": FlashDano=" + (hud != null));
    }
}
