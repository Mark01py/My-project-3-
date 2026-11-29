using UnityEditor;
using UnityEngine;

// zumbis nao desistem da perseguicao por distancia e usam a velocidade de referencia do Walk
public static class ZumbiPerseguicao
{
    static readonly string[] Prefabs =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    public static void Aplicar()
    {
        foreach (var caminho in Prefabs)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);
            var brain = raiz.GetComponent<EnemyBrain>();
            if (brain != null)
            {
                brain.maxChaseDistance = 1000f;
                brain.groundFeet = true;
                brain.footOffset = 0.15f;
                brain.walkReferenceSpeed = 2f;
            }
            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Perseguicao ajustada: " + caminho);
        }
        AssetDatabase.SaveAssets();
    }
}
