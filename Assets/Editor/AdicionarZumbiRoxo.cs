using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// adiciona o zumbi roxo (Zumbi 2) como segundo prefab dos Spawners que ainda nao o usam
public static class AdicionarZumbiRoxo
{
    const string Roxo = "Assets/Prefab/Zumbi 2.prefab";
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity",
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        var roxo = AssetDatabase.LoadAssetAtPath<GameObject>(Roxo);
        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            int alterados = 0;
            foreach (var s in Object.FindObjectsByType<Spawner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var so = new SerializedObject(s);
                var p1 = so.FindProperty("prefabToSpawn");
                var p2 = so.FindProperty("secondPrefabToSpawn");
                var p3 = so.FindProperty("thirdPrefabToSpawn");
                bool jaTem = p1.objectReferenceValue == roxo || p2.objectReferenceValue == roxo || p3.objectReferenceValue == roxo;
                if (jaTem) continue;

                var livre = p2.objectReferenceValue == null ? p2 : (p3.objectReferenceValue == null ? p3 : null);
                if (livre == null) continue;
                livre.objectReferenceValue = roxo;
                so.ApplyModifiedProperties();
                alterados++;
            }
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("Zumbi roxo adicionado em " + caminho + ": " + alterados + " spawner(s)");
        }
    }
}
