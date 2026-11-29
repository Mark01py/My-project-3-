using UnityEditor;
using UnityEngine;

// remove o Animator antigo (desligado, controller Zombie1) da raiz dos zumbis e deixa os zumbis
// perceberem o player de longe, como no jogo original
public static class ZumbiAnimatorRaiz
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

            var animRaiz = raiz.GetComponent<Animator>();
            if (animRaiz != null) Object.DestroyImmediate(animRaiz);

            var percepcao = raiz.GetComponent<EnemyPerception>();
            if (percepcao != null)
            {
                percepcao.viewDistance = 200f;
                percepcao.viewAngle = 360f;
                percepcao.hearRadius = 200f;
            }

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Animator da raiz removido: " + caminho);
        }
        AssetDatabase.SaveAssets();
    }
}
