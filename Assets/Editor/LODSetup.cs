using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// LOD (Level of Detail): objetos de cenario com muitos triangulos ganham uma versao simplificada para a distancia.
// A malha simplificada e gerada por agrupamento de vertices em grade (vertex clustering) e salva em Assets/Objects/LOD.
public static class LODSetup
{
    const string PastaLod = "Assets/Objects/LOD/";
    const int LimiteTriangulos = 1000;
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        Directory.CreateDirectory(PastaLod);
        var cache = new Dictionary<Mesh, Mesh>();

        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            int objetos = 0; long antes = 0, depois = 0;

            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                if (mr.GetComponent<LODGroup>() != null || mr.GetComponentInParent<LODGroup>() != null) continue;
                if (mr.transform.IsChildOf(GameObject.FindWithTag("Player").transform)) continue;

                int tris = Triangulos(mf.sharedMesh);
                if (tris <= LimiteTriangulos) continue;

                if (!cache.TryGetValue(mf.sharedMesh, out var simples))
                {
                    simples = Simplificar(mf.sharedMesh, Mathf.Max(150, tris / 20));
                    string nome = PastaLod + mf.sharedMesh.name.Replace(' ', '_') + "_LOD1.asset";
                    AssetDatabase.CreateAsset(simples, nome);
                    cache[mf.sharedMesh] = simples;
                    Debug.Log("LOD malha " + mf.sharedMesh.name + ": " + tris + " -> " + Triangulos(simples) + " triangulos");
                }

                var filho = new GameObject("LOD1");
                filho.transform.SetParent(mr.transform, false);
                filho.AddComponent<MeshFilter>().sharedMesh = simples;
                var r1 = filho.AddComponent<MeshRenderer>();
                r1.sharedMaterials = mr.sharedMaterials;
                r1.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                var lod = mr.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]
                {
                    new LOD(0.10f, new Renderer[] { mr }),   // perto: malha original
                    new LOD(0.015f, new Renderer[] { r1 }),  // longe: malha simplificada; abaixo disso, nao desenha
                });
                lod.RecalculateBounds();

                objetos++; antes += tris; depois += Triangulos(simples);
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("LOD " + cena.name + ": " + objetos + " objetos com LODGroup; triangulos (LOD0 -> LOD1): " + antes + " -> " + depois);
        }
        AssetDatabase.SaveAssets();
    }

    static int Triangulos(Mesh m)
    {
        int t = 0;
        for (int i = 0; i < m.subMeshCount; i++) t += (int)(m.GetIndexCount(i) / 3);
        return t;
    }

    // agrupa os vertices por celula de uma grade; quanto maior a celula, menos triangulos
    static Mesh Simplificar(Mesh origem, int alvo)
    {
        var verts = origem.vertices;
        var uvs = origem.uv;
        var b = origem.bounds;
        float maior = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));

        for (int celulas = 48; celulas >= 3; celulas -= 2)
        {
            var m = Agrupar(origem, verts, uvs, b, maior / celulas);
            if (Triangulos(m) <= alvo || celulas <= 5) return m;
        }
        return Agrupar(origem, verts, uvs, b, maior / 3f);
    }

    static Mesh Agrupar(Mesh origem, Vector3[] verts, Vector2[] uvs, Bounds b, float celula)
    {
        var mapa = new Dictionary<Vector3Int, int>();
        var novos = new List<Vector3>(); var soma = new List<Vector3>(); var somaUv = new List<Vector2>(); var cont = new List<int>();
        var destino = new int[verts.Length];

        for (int i = 0; i < verts.Length; i++)
        {
            var c = Vector3Int.FloorToInt((verts[i] - b.min) / celula);
            if (!mapa.TryGetValue(c, out int id))
            {
                id = novos.Count; mapa[c] = id; novos.Add(Vector3.zero); soma.Add(Vector3.zero); somaUv.Add(Vector2.zero); cont.Add(0);
            }
            soma[id] += verts[i]; if (uvs.Length == verts.Length) somaUv[id] += uvs[i]; cont[id]++; destino[i] = id;
        }
        for (int i = 0; i < novos.Count; i++) { novos[i] = soma[i] / cont[i]; somaUv[i] /= cont[i]; }

        var m = new Mesh { name = origem.name + "_LOD1", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        m.SetVertices(novos);
        if (uvs.Length == verts.Length) m.SetUVs(0, somaUv);
        m.subMeshCount = origem.subMeshCount;
        for (int s = 0; s < origem.subMeshCount; s++)
        {
            var tris = origem.GetTriangles(s);
            var lista = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = destino[tris[t]], bb = destino[tris[t + 1]], c = destino[tris[t + 2]];
                if (a == bb || bb == c || a == c) continue;
                lista.Add(a); lista.Add(bb); lista.Add(c);
            }
            m.SetTriangles(lista, s);
        }
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
}
