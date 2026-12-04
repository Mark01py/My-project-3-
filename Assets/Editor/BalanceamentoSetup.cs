using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// liga o DifficultyScaler nas fases e alonga a invencibilidade do jogador apos um golpe (0,5 s -> 1 s)
public static class BalanceamentoSetup
{
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        foreach (var c in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(c, OpenSceneMode.Single);
            if (Object.FindFirstObjectByType<DifficultyScaler>() == null)
                new GameObject("Dificuldade").AddComponent<DifficultyScaler>();

            var vida = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
            var so = new SerializedObject(vida);
            so.FindProperty("invincibilityDuration").floatValue = 1f;
            so.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("BAL " + cena.name + ": DifficultyScaler ligado; invencibilidade 1 s");
        }
        AssetDatabase.SaveAssets();
    }
}
