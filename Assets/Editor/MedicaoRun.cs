using UnityEditor;
using UnityEditor.SceneManagement;

public static class MedicaoRun
{
    // modos: A = sem batching e sem occlusion; B = static batching; C = static batching + occlusion
    public static void Rodar()
    {
        string modo = "A";
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++) if (args[i] == "-medir") modo = args[i + 1];

        DefinirBatching(true, false);
        EditorSceneManager.OpenScene("Assets/Scenes/Scene 1.unity", OpenSceneMode.Single);
        EditorApplication.isPlaying = true;
    }

    // Static/Dynamic Batching do Standalone (Project Settings > Player > Other Settings)
    public static void DefinirBatching(bool estatico, bool dinamico)
    {
        var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var lista = so.FindProperty("m_BuildTargetBatching");
        for (int i = 0; i < lista.arraySize; i++)
        {
            var e = lista.GetArrayElementAtIndex(i);
            if (e.FindPropertyRelative("m_BuildTarget").stringValue != "Standalone") continue;
            e.FindPropertyRelative("m_StaticBatching").intValue = estatico ? 1 : 0;
            e.FindPropertyRelative("m_DynamicBatching").intValue = dinamico ? 1 : 0;
        }
        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }
}
