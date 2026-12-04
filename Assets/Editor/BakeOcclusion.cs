using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Occlusion Culling: faz o Bake nas cenas de jogo. Os objetos de cenario ja estao marcados como
// Occluder Static / Occludee Static; o bake gera os dados que a camera usa para nao desenhar o que esta escondido.
public static class BakeOcclusion
{
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // parametros do bake (aba Bake da janela Occlusion Culling)
            StaticOcclusionCulling.smallestOccluder = 2f;   // menor objeto que ainda pode esconder outros
            StaticOcclusionCulling.smallestHole = 0.25f;    // menor abertura por onde a camera "enxerga"
            StaticOcclusionCulling.backfaceThreshold = 100f;

            int ocludentes = 0, ocluidos = 0;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var f = GameObjectUtility.GetStaticEditorFlags(r.gameObject);
                if ((f & StaticEditorFlags.OccluderStatic) != 0) ocludentes++;
                if ((f & StaticEditorFlags.OccludeeStatic) != 0) ocluidos++;
            }

            bool ok = StaticOcclusionCulling.Compute();
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);

            var cam = Camera.main;
            Debug.Log("OCC " + cena.name + ": bake=" + ok + " occluders=" + ocludentes + " occludees=" + ocluidos
                + " camera.useOcclusionCulling=" + (cam != null ? cam.useOcclusionCulling.ToString() : "sem MainCamera")
                + " dados=" + StaticOcclusionCulling.umbraDataSize + " bytes");
        }
        AssetDatabase.SaveAssets();
    }
}
