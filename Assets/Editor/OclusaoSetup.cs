using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;

// Occlusion Area + Occlusion Portals: cria a area de oclusao que cobre a fase (permite que objetos dinamicos,
// como os zumbis, sejam ocultados pela geometria) e coloca um OcclusionPortal em cada porta (KeyDoor).
// Depois refaz o bake do Occlusion Culling.
public static class OclusaoSetup
{
    static readonly string[] Cenas = { "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity", "Assets/Scenes/Scene 3.unity" };

    public static void Aplicar()
    {
        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // limites da fase = soma dos renderers (com folga para a camera e o player ficarem dentro da area)
            Bounds b = new Bounds(); bool ini = false;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            { if (!ini) { b = r.bounds; ini = true; } else b.Encapsulate(r.bounds); }
            b.Expand(new Vector3(24f, 8f, 16f));

            var area = Object.FindFirstObjectByType<OcclusionArea>();
            if (area == null)
            {
                var go = new GameObject("Area de Oclusao");
                area = go.AddComponent<OcclusionArea>();
            }
            area.transform.position = Vector3.zero;
            area.center = b.center; area.size = b.size;
            var so = new SerializedObject(area);
            var vol = so.FindProperty("m_IsViewVolume");
            if (vol != null) { vol.boolValue = true; so.ApplyModifiedProperties(); }

            int portais = 0;
            foreach (var porta in Object.FindObjectsByType<KeyDoor>(FindObjectsSortMode.None))
            {
                var p = porta.GetComponent<OcclusionPortal>();
                if (p == null) p = porta.gameObject.AddComponent<OcclusionPortal>();
                p.open = false;
                portais++;
            }

            StaticOcclusionCulling.smallestOccluder = 2f;
            StaticOcclusionCulling.smallestHole = 0.25f;
            StaticOcclusionCulling.backfaceThreshold = 100f;
            bool ok = StaticOcclusionCulling.Compute();
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("OCL " + cena.name + ": area centro=" + area.center + " tam=" + area.size + " viewVolume=" + (vol != null ? vol.boolValue.ToString() : "n/d") + " portais=" + portais + " bake=" + ok + " dados=" + StaticOcclusionCulling.umbraDataSize + " bytes");
        }
        AssetDatabase.SaveAssets();
    }
}
