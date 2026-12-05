using UnityEditor; using UnityEditor.SceneManagement;
public static class OclusaoDemoRun { public static void Rodar() { EditorSceneManager.OpenScene("Assets/Scenes/OclusaoDemo.unity", OpenSceneMode.Single); EditorApplication.isPlaying = true; } }
