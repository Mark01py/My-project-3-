using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// iluminacao das fases: ambiente com cor fixa mais clara e uma luz de preenchimento (sem sombra) do lado oposto
// ao sol, para as paredes viradas para a camera nao ficarem pretas
public static class LuzSetup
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

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.50f, 0.50f, 0.58f);
            RenderSettings.ambientIntensity = 1f;

            if (GameObject.Find("Luz de preenchimento") == null)
            {
                var go = new GameObject("Luz de preenchimento");
                var l = go.AddComponent<Light>();
                l.type = LightType.Directional;
                l.intensity = 0.9f;
                l.color = new Color(1f, 0.93f, 0.85f);
                l.shadows = LightShadows.None;
                go.transform.rotation = Quaternion.Euler(40f, 160f, 0f);
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("LUZ " + cena.name + ": ambiente claro e luz de preenchimento");
        }
        AssetDatabase.SaveAssets();
    }
}
