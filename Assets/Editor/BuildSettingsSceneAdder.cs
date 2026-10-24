using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Utility to add scenes to Build Settings. It also attempts to auto-add "Scene2" on script reload.
public class BuildSettingsSceneAdder : EditorWindow
{
    private string sceneNameToAdd = "Scene2";
    private Vector2 scrollPos;
    private string[] allScenes;
    private bool[] selected;

    [MenuItem("Window/Build Settings Scene Adder")]
    public static void ShowWindow()
    {
        GetWindow<BuildSettingsSceneAdder>("Build Scene Adder");
    }

    [InitializeOnLoadMethod]
    private static void TryAutoAddScene2()
    {
        // Attempt to find a scene asset named "Scene2" and add it to build settings if not present.
        string[] guids = AssetDatabase.FindAssets("t:Scene Scene2");
        if (guids == null || guids.Length == 0) return;

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        if (string.IsNullOrEmpty(path)) return;

        // Check if already in build settings
        var scenes = EditorBuildSettings.scenes.ToList();
        bool exists = scenes.Any(s => s.path == path);
        if (!exists)
        {
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("Auto-added Scene2 to Build Settings: " + path);
        }
    }

    void OnEnable()
    {
        RefreshSceneList();
    }

    void RefreshSceneList()
    {
        var guids = AssetDatabase.FindAssets("t:Scene");
        allScenes = guids.Select(g => AssetDatabase.GUIDToAssetPath(g)).ToArray();
        selected = new bool[allScenes.Length];
    }

    void OnGUI()
    {
        GUILayout.Label("Add scenes to Build Settings", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();
        sceneNameToAdd = EditorGUILayout.TextField("Scene name:", sceneNameToAdd);
        if (GUILayout.Button("Add by name", GUILayout.Width(100)))
        {
            AddSceneByName(sceneNameToAdd);
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Refresh scene list")) RefreshSceneList();

        if (allScenes == null || allScenes.Length == 0)
        {
            GUILayout.Label("No scenes found in project.");
            return;
        }

        GUILayout.Label("Scenes in project:");
        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(200));
        for (int i = 0; i < allScenes.Length; i++)
        {
            selected[i] = EditorGUILayout.ToggleLeft(allScenes[i], selected[i]);
        }
        GUILayout.EndScrollView();

        if (GUILayout.Button("Add selected scenes to Build Settings"))
        {
            AddSelectedScenes();
        }
    }

    void AddSceneByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        var guids = AssetDatabase.FindAssets("t:Scene " + name);
        if (guids == null || guids.Length == 0)
        {
            EditorUtility.DisplayDialog("Scene not found", "No scene with name '" + name + "' found in the project.", "OK");
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        AddScenePathToBuild(path);
    }

    void AddSelectedScenes()
    {
        for (int i = 0; i < allScenes.Length; i++)
        {
            if (selected[i]) AddScenePathToBuild(allScenes[i]);
        }
        EditorUtility.DisplayDialog("Done", "Selected scenes added to Build Settings.", "OK");
    }

    void AddScenePathToBuild(string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        var scenes = EditorBuildSettings.scenes.ToList();
        bool exists = scenes.Any(s => s.path == path);
        if (!exists)
        {
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("Added scene to Build Settings: " + path);
        }
    }
}
