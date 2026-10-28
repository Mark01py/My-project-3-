using UnityEditor;
using UnityEditor.SceneManagement;

public static class SkatistaBatch
{
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity",
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    public static void Executar()
    {
        for (int i = 0; i < Cenas.Length; i++)
        {
            var cena = EditorSceneManager.OpenScene(Cenas[i], OpenSceneMode.Single);
            if (i == 0) SkatistaAnimatorSetup.Configurar(); // controller + equipa a primeira cena
            else SkatistaEquiparItens.Equipar();
            EditorSceneManager.SaveScene(cena);
        }
        AssetDatabase.SaveAssets();
    }
}
