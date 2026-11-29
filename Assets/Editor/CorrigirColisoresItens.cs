using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// colisores solidos da garrafa/vape dentro do Player empurram o Player ao iniciar o jogo:
// deixa todos como trigger (a garrafa continua acertando inimigos por OnTriggerEnter)
public static class CorrigirColisoresItens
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
            int alterados = 0;
            foreach (var c in player.GetComponentsInChildren<Collider>(true))
            {
                if (c.transform == player.transform) continue; // colisor do proprio Player
                bool solido = !c.isTrigger;
                Debug.Log("COL " + cena.name + " " + c.name + " (" + c.GetType().Name + ") trigger=" + c.isTrigger + " rb=" + (c.attachedRigidbody != null ? c.attachedRigidbody.name + " kin=" + c.attachedRigidbody.isKinematic : "-"));
                if (solido) { c.isTrigger = true; alterados++; }
            }
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("COL " + cena.name + ": " + alterados + " colisor(es) solido(s) virou trigger");
        }
    }
}
