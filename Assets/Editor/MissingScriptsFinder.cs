using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Editor window que encontra e remove componentes faltantes (Missing Mono Scripts)
public class MissingScriptsFinder : EditorWindow
{
    private Vector2 scrollPos;
    private List<string> results = new List<string>();

    [MenuItem("Window/Missing Scripts Finder")]
    public static void ShowWindow()
    {
        GetWindow<MissingScriptsFinder>("Missing Scripts Finder");
    }

    void OnGUI()
    {
        GUILayout.Label("Scan de componentes faltando", EditorStyles.boldLabel);

        if (GUILayout.Button("Scan Open Scenes"))
        {
            ScanOpenScenes();
        }

        if (GUILayout.Button("Scan Scenes In Build Settings"))
        {
            if (EditorUtility.DisplayDialog("Scan scenes in build settings", "This will open each scene additively to scan for missing scripts. Make sure to save your work.", "Continue", "Cancel"))
            {
                ScanScenesInBuildSettings();
            }
        }

        if (results.Count > 0)
        {
            if (GUILayout.Button("Remove Missing Components (selected scenes)"))
            {
                if (EditorUtility.DisplayDialog("Confirm remove", "Remove all Missing (Mono Script) components found in the current results? This action can be undone with Undo.", "Remove", "Cancel"))
                {
                    RemoveMissingFromOpenScenes();
                    ScanOpenScenes();
                }
            }

            GUILayout.Space(8);
            GUILayout.Label("Results:", EditorStyles.boldLabel);
            scrollPos = GUILayout.BeginScrollView(scrollPos);
            foreach (var line in results)
            {
                GUILayout.Label(line);
            }
            GUILayout.EndScrollView();
        }
    }

    void ScanOpenScenes()
    {
        results.Clear();

        int sceneCount = EditorSceneManager.sceneCount;
        for (int i = 0; i < sceneCount; i++)
        {
            Scene scene = EditorSceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                ScanGameObject(root, scene.path);
            }
        }

        if (results.Count == 0)
        {
            results.Add("No missing scripts found in open scenes.");
        }
    }

    void ScanScenesInBuildSettings()
    {
        results.Clear();

        var buildScenes = EditorBuildSettings.scenes;
        string currentScenePath = SceneManager.GetActiveScene().path;

        foreach (var buildScene in buildScenes)
        {
            if (!buildScene.enabled) continue;

            var scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Additive);
            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                ScanGameObject(root, scene.path);
            }

            EditorSceneManager.CloseScene(scene, true);
        }

        // reopen previous active scene if needed
        if (!string.IsNullOrEmpty(currentScenePath)) EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);

        if (results.Count == 0)
        {
            results.Add("No missing scripts found in build scenes.");
        }
    }

    void ScanGameObject(GameObject go, string scenePath)
    {
        var components = go.GetComponents<Component>();
        bool found = false;
        for (int i = 0; i < components.Length; i++)
        {
            if (components[i] == null)
            {
                results.Add($"Missing script in Scene: {scenePath} -> GameObject: {GetGameObjectPath(go)}");
                found = true;
                break;
            }
        }

        if (!found)
        {
            // recurse
            foreach (Transform child in go.transform)
            {
                ScanGameObject(child.gameObject, scenePath);
            }
        }
    }

    string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform t = obj.transform;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }

    void RemoveMissingFromOpenScenes()
    {
        int sceneCount = EditorSceneManager.sceneCount;
        for (int i = 0; i < sceneCount; i++)
        {
            Scene scene = EditorSceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                RemoveMissingRecursive(root);
            }
        }
    }

    void RemoveMissingRecursive(GameObject go)
    {
        // GameObjectUtility has helper to remove missing scripts
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);

        foreach (Transform child in go.transform)
        {
            RemoveMissingRecursive(child.gameObject);
        }
    }
}
