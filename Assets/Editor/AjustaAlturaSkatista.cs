using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;

// Sobe o visual do Skatista para a sola ficar no piso (antes a malha afundava ~0,3 no chao)
public static class AjustaAlturaSkatista
{
    const float SOBE_LOCAL = 0.17f; // o pai tem escala Y 2 => 0,34 no mundo
    public static void Rodar()
    {
        foreach (var cena in new[] { "Scene 1", "Scene 2", "Scene 3" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + cena + ".unity", OpenSceneMode.Single);
            var pm = Object.FindFirstObjectByType<PlayerMovement>();
            foreach (var a in pm.GetComponentsInChildren<Animator>())
            {
                if (!a.isHuman) continue;
                var p = a.transform.localPosition;
                if (p.y > -1.0f) { Debug.Log("AJ " + cena + " ja ajustado y=" + p.y); continue; }
                a.transform.localPosition = new Vector3(p.x, p.y + SOBE_LOCAL, p.z);
                Debug.Log("AJ " + cena + " " + p.y + " -> " + a.transform.localPosition.y);
            }
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }
        EditorApplication.Exit(0);
    }
}
