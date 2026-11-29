using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// Layers/LayerMask, Physic Materials, area de perigo (Trigger), pontos de patrulha e percepcao dos zumbis
public static class ConteudoFisicaSetup
{
    const int LayerPlayer = 6, LayerEnemy = 7, LayerInteractable = 8;
    const string PastaPrefab = "Assets/Prefab/Mecanicas/";
    const string PastaFisica = "Assets/Physics/";
    const string PastaMat = "Assets/Materials/Mecanicas/";
    static readonly string[] Zumbis = { "Assets/Prefab/Zumbi.prefab", "Assets/Prefab/Zumbi 1.prefab", "Assets/Prefab/Zumbi 2.prefab" };
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        Directory.CreateDirectory(PastaFisica);
        Directory.CreateDirectory(PastaMat);
        CriarLayers();
        CriarPlataformasFisicas();
        CriarAreaPerigo();
        AjustarPrefabsInterativos();
        foreach (var c in Cenas) AjustarCena(c);
        AssetDatabase.SaveAssets();
    }

    // ---------- Layers ----------
    static void CriarLayers()
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagManager.FindProperty("layers");
        Definir(layers, LayerPlayer, "Player");
        Definir(layers, LayerEnemy, "Enemy");
        Definir(layers, LayerInteractable, "Interactable");
        tagManager.ApplyModifiedProperties();
        Debug.Log("FIS layers: " + layers.GetArrayElementAtIndex(LayerPlayer).stringValue + ", "
            + layers.GetArrayElementAtIndex(LayerEnemy).stringValue + ", " + layers.GetArrayElementAtIndex(LayerInteractable).stringValue);
    }

    static void Definir(SerializedProperty layers, int indice, string nome)
    {
        var p = layers.GetArrayElementAtIndex(indice);
        if (string.IsNullOrEmpty(p.stringValue)) p.stringValue = nome;
    }

    // ---------- Physic Materials + 3 plataformas ----------
    static void CriarPlataformasFisicas()
    {
        var gelo = FisicaMaterial("Gelo", 0.02f, 0.02f, 0f, PhysicsMaterialCombine.Minimum);
        var normal = FisicaMaterial("Normal", 0.6f, 0.6f, 0f, PhysicsMaterialCombine.Average);
        var borracha = FisicaMaterial("Borracha", 1f, 1f, 0.9f, PhysicsMaterialCombine.Maximum);

        Plataforma("PlataformaGelo", gelo, new Color(0.6f, 0.85f, 1f));
        Plataforma("PlataformaNormal", normal, new Color(0.6f, 0.6f, 0.6f));
        Plataforma("PlataformaBorracha", borracha, new Color(0.9f, 0.3f, 0.3f));
    }

    static PhysicsMaterial FisicaMaterial(string nome, float dinamico, float estatico, float quique, PhysicsMaterialCombine combine)
    {
        string caminho = PastaFisica + nome + ".asset";
        var m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(caminho);
        if (m != null) return m;
        m = new PhysicsMaterial(nome)
        {
            dynamicFriction = dinamico,
            staticFriction = estatico,
            bounciness = quique,
            frictionCombine = combine,
            bounceCombine = combine,
        };
        AssetDatabase.CreateAsset(m, caminho);
        return m;
    }

    static void Plataforma(string nome, PhysicsMaterial fisica, Color cor)
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
        p.name = nome;
        p.transform.localScale = new Vector3(4f, 0.3f, 4f);
        p.GetComponent<Collider>().sharedMaterial = fisica; // o Physic Material fica no Collider
        p.GetComponent<Renderer>().sharedMaterial = Material(nome, cor);
        Salvar(p, nome);
    }

    // ---------- Area de perigo (Trigger) ----------
    static void CriarAreaPerigo()
    {
        var a = GameObject.CreatePrimitive(PrimitiveType.Cube);
        a.name = "AreaPerigo";
        a.transform.localScale = new Vector3(4f, 0.2f, 4f);
        a.GetComponent<Renderer>().sharedMaterial = Material("AreaPerigo", new Color(0.9f, 0.1f, 0.1f));
        var col = a.GetComponent<Collider>();
        col.isTrigger = true;
        a.AddComponent<DamageZone>();
        Salvar(a, "AreaPerigo");
    }

    // ---------- Layer Interactable nos prefabs interativos ----------
    static void AjustarPrefabsInterativos()
    {
        foreach (var nome in new[] { "PortaHinge", "ElevadorFisico" })
        {
            string caminho = PastaPrefab + nome + ".prefab";
            var raiz = PrefabUtility.LoadPrefabContents(caminho);
            SetLayer(raiz, LayerInteractable);
            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
        }
    }


    // ---------- Cenas ----------
    static void AjustarCena(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            SetLayer(player, LayerPlayer);
            var interactor = player.GetComponent<PlayerInteractor>();
            if (interactor != null)
            {
                var so = new SerializedObject(interactor);
                so.FindProperty("interactableMask.m_Bits").intValue = 1 << LayerInteractable;
                so.ApplyModifiedProperties();
            }
            var noise = player.GetComponent<PlayerNoise>();
            if (noise != null)
            {
                var so = new SerializedObject(noise);
                so.FindProperty("enemyLayer.m_Bits").intValue = 1 << LayerEnemy;
                so.ApplyModifiedProperties();
            }
        }

        int pontos = 0;
        foreach (var s in Object.FindObjectsByType<Spawner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            pontos += CriarPontosDePatrulha(s);

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("FIS " + cena.name + ": player na layer Player, " + pontos + " pontos de patrulha criados");
    }

    // PatrolPoint_A..D em volta do spawner, encaixados no NavMesh
    static int CriarPontosDePatrulha(Spawner spawner)
    {
        var pasta = spawner.transform.Find("PatrolPoints");
        if (pasta != null) Object.DestroyImmediate(pasta.gameObject);

        var raiz = new GameObject("PatrolPoints");
        raiz.transform.SetParent(spawner.transform, false);

        Vector3[] offsets = { new Vector3(9, 0, 9), new Vector3(-9, 0, 9), new Vector3(-9, 0, -9), new Vector3(9, 0, -9) };
        string[] nomes = { "PatrolPoint_A", "PatrolPoint_B", "PatrolPoint_C", "PatrolPoint_D" };
        var lista = new System.Collections.Generic.List<Transform>();

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector3 alvo = spawner.transform.position + offsets[i];
            if (!NavMesh.SamplePosition(alvo, out NavMeshHit hit, 8f, NavMesh.AllAreas)) continue;

            var p = new GameObject(nomes[i]);
            p.transform.SetParent(raiz.transform, true);
            p.transform.position = hit.position;
            lista.Add(p.transform);
        }

        var so = new SerializedObject(spawner);
        var array = so.FindProperty("patrolPoints");
        array.arraySize = lista.Count;
        for (int i = 0; i < lista.Count; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = lista[i];
        so.ApplyModifiedProperties();
        return lista.Count;
    }

    // ---------- helpers ----------
    static void SetLayer(GameObject go, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
    }

    static Material Material(string nome, Color cor)
    {
        string caminho = PastaMat + nome + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", cor);
        AssetDatabase.CreateAsset(m, caminho);
        return m;
    }

    static void Salvar(GameObject go, string nome)
    {
        PrefabUtility.SaveAsPrefabAsset(go, PastaPrefab + nome + ".prefab");
        Object.DestroyImmediate(go);
    }
}
