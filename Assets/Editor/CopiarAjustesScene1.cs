using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// copia da Scene 1 os ajustes manuais de posicao/rotacao/escala da garrafa e do vape (e dos filhos deles)
public static class CopiarAjustesScene1
{
    static readonly string[] Destinos =
    {
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };
    static readonly string[] Itens = { "Garrafa", "vape" };

    struct Local { public Vector3 pos; public Quaternion rot; public Vector3 scale; }

    public static void Aplicar()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Scene 1.unity", OpenSceneMode.Single);
        var player1 = GameObject.FindWithTag("Player");
        var ref1 = new Dictionary<string, Local>();
        foreach (var nome in Itens)
        {
            var raiz = Achar(player1.transform, nome);
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                ref1[nome + "/" + Caminho(raiz, t)] = new Local { pos = t.localPosition, rot = t.localRotation, scale = t.localScale };
        }
        Debug.Log("COPIA referencia com " + ref1.Count + " transforms");

        foreach (var caminho in Destinos)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            var player = GameObject.FindWithTag("Player");
            int n = 0;
            foreach (var nome in Itens)
            {
                var raiz = Achar(player.transform, nome);
                if (raiz == null) { Debug.LogWarning("Sem " + nome + " em " + caminho); continue; }
                foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                {
                    if (!ref1.TryGetValue(nome + "/" + Caminho(raiz, t), out var l)) continue;
                    t.localPosition = l.pos; t.localRotation = l.rot; t.localScale = l.scale;
                    n++;
                }
            }
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("COPIA aplicada em " + caminho + ": " + n + " transforms");
        }
    }

    static Transform Achar(Transform raiz, string nome)
    {
        foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
            if (t.name == nome) return t;
        return null;
    }

    static string Caminho(Transform raiz, Transform t)
    {
        if (t == raiz) return "";
        string c = t.name;
        for (var p = t.parent; p != null && p != raiz; p = p.parent) c = p.name + "/" + c;
        return c;
    }
}
