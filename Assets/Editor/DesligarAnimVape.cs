using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// desliga o Animator proprio do vape em todas as cenas: so a animacao de beber do Skatista fica
public static class DesligarAnimVape
{
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity",
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            var player = GameObject.FindWithTag("Player");
            int n = 0;
            foreach (var a in player.GetComponentsInChildren<Animator>(true))
            {
                if (a.isHuman) continue; // o do Skatista fica
                if (a.transform.name != "vape") continue;
                if (a.enabled) { a.enabled = false; n++; }
            }
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("VAPE " + cena.name + ": " + n + " animator(es) desligado(s)");
        }
    }
}
