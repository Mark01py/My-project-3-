using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// zumbi gerado com escala 4.23 nos tres eixos e o modelo filho com escala 1 nos tres eixos
public static class ZumbiEscala
{
    const float EscalaZumbi = 4.23f;

    static readonly string[] Prefabs =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    [MenuItem("Tools/Escala dos zumbis (4.23 / modelo 1)")]
    public static void Aplicar()
    {
        foreach (var caminho in Prefabs)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);
            raiz.transform.localScale = Vector3.one * EscalaZumbi;

            var filho = raiz.transform.Find("Modelo");
            if (filho != null)
            {
                filho.localScale = Vector3.one;
                filho.localPosition = Vector3.zero; // pivo do modelo fica nos pes
            }

            // a IA nao mexe mais na escala do modelo
            var brain = raiz.GetComponent<EnemyBrain>();
            if (brain != null) brain.modelWorldScale = 0f;

            // com a raiz em 4.23 o colisor antigo (raio 1, altura 2) ficaria gigante:
            // recalcula em unidades locais para dar ~0.9 de raio e ~3.8 de altura no mundo
            var capsula = raiz.GetComponent<CapsuleCollider>();
            if (capsula != null)
            {
                capsula.radius = 0.22f;
                capsula.height = 0.9f;
                capsula.center = new Vector3(0f, 0.45f, 0f);
            }

            // a raiz agora fica nos pes, em cima do NavMesh
            var agent = raiz.GetComponent<NavMeshAgent>();
            if (agent != null) agent.baseOffset = 0f;

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Escala aplicada: " + caminho);
        }
        AssetDatabase.SaveAssets();
    }
}
