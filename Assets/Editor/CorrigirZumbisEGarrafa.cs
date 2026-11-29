using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// reduz o NavMeshAgent dos zumbis (raio 1 x escala 4.23 travava os agentes entre si),
// mantem o Animator sempre atualizando e desliga o Animator proprio da garrafa
public static class CorrigirZumbisEGarrafa
{
    static readonly string[] Prefabs =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity",
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        foreach (var caminho in Prefabs)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);

            var agent = raiz.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.radius = 0.22f;
                agent.height = 0.9f;
                agent.baseOffset = 0f;
                agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            }

            foreach (var a in raiz.GetComponentsInChildren<Animator>(true))
                a.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Zumbi corrigido: " + caminho);
        }

        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            foreach (var g in Object.FindObjectsByType<Garrafa>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var anim = g.GetComponent<Animator>();
                if (anim != null) anim.enabled = false;
            }

            var player = GameObject.FindWithTag("Player");
            if (player != null)
                foreach (var a in player.GetComponentsInChildren<Animator>(true))
                    Debug.Log("DIAG " + cena.name + " animator no player: " + a.name + " enabled=" + a.enabled
                        + " controller=" + (a.runtimeAnimatorController != null ? a.runtimeAnimatorController.name : "NULO"));

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("Garrafa ajustada em " + caminho);
        }
        AssetDatabase.SaveAssets();
    }
}
