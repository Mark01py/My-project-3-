using UnityEditor;
using UnityEngine;

// ajusta os prefabs dos zumbis: escala do modelo e percepcao mais ampla
public static class ZumbiAjuste
{
    static readonly string[] Prefabs =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    [MenuItem("Tools/Ajustar zumbis (escala e percepcao)")]
    public static void Aplicar()
    {
        foreach (var caminho in Prefabs)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);

            var percepcao = raiz.GetComponent<EnemyPerception>();
            if (percepcao != null)
            {
                percepcao.viewDistance = 40f;
                percepcao.viewAngle = 180f;
                percepcao.hearRadius = 8f;
            }

            var brain = raiz.GetComponent<EnemyBrain>();
            if (brain != null)
            {
                brain.modelWorldScale = 3.71f;
                brain.reactionTime = 0.2f;
                brain.patrolSpeed = 2f;
                brain.maxChaseDistance = 60f;
            }

            // mesmo valor que a IA aplica em runtime, para o prefab ja aparecer certo na cena
            var filho = raiz.transform.Find("Modelo");
            if (filho != null)
            {
                Vector3 pai = raiz.transform.lossyScale;
                var agent = raiz.GetComponent<UnityEngine.AI.NavMeshAgent>();
                float baseOffset = agent != null ? agent.baseOffset : 1f;
                filho.localScale = new Vector3(3.71f / pai.x, 3.71f / pai.y, 3.71f / pai.z);
                filho.localPosition = new Vector3(0f, -baseOffset / pai.y, 0f);
            }

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Zumbi ajustado: " + caminho);
        }
        AssetDatabase.SaveAssets();
    }
}
