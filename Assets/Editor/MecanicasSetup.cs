using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// cria os prefabs das mecanicas e liga interacao/inventario/objetivos nas cenas
public static class MecanicasSetup
{
    const string PastaPrefabs = "Assets/Prefab/Mecanicas/";
    const string PastaMateriais = "Assets/Materials/Mecanicas/";
    const string PhysicsPath = "Assets/Physics/SemAtrito.asset";

    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity",
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    [MenuItem("Tools/Aplicar mecanicas (fisica, interacao, objetivos)")]
    public static void Aplicar()
    {
        Directory.CreateDirectory(PastaPrefabs);
        Directory.CreateDirectory(PastaMateriais);
        Directory.CreateDirectory("Assets/Physics");
        AssetDatabase.Refresh();

        var semAtrito = CriarPhysicsMaterial();
        CriarPrefabs();
        CriarItemExemplo();

        foreach (var caminho in Cenas)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            LigarNaCena(semAtrito);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("Mecanicas ligadas em " + caminho);
        }
        AssetDatabase.SaveAssets();
    }

    static PhysicsMaterial CriarPhysicsMaterial()
    {
        var existente = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(PhysicsPath);
        if (existente != null) return existente;

        // atrito zero no player: nao "gruda" em paredes e quinas ao andar
        var material = new PhysicsMaterial("SemAtrito")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            bounciness = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Minimum,
        };
        AssetDatabase.CreateAsset(material, PhysicsPath);
        return material;
    }

    static void CriarPrefabs()
    {
        // checkpoint: disco achatado, trigger
        var cp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cp.name = "Checkpoint";
        cp.transform.localScale = new Vector3(1.5f, 0.1f, 1.5f);
        cp.GetComponent<Collider>().isTrigger = true;
        cp.GetComponent<Renderer>().sharedMaterial = Material("Checkpoint", new Color(1f, 0.6f, 0f));
        cp.AddComponent<Checkpoint>();
        Salvar(cp, "Checkpoint");

        // caixa destrutivel
        var caixa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        caixa.name = "CaixaDestrutivel";
        caixa.GetComponent<Renderer>().sharedMaterial = Material("Caixa", new Color(0.55f, 0.35f, 0.2f));
        caixa.AddComponent<Destructible>();
        Salvar(caixa, "CaixaDestrutivel");

        // plataforma movel
        var plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plat.name = "PlataformaMovel";
        plat.transform.localScale = new Vector3(3f, 0.3f, 3f);
        plat.GetComponent<Renderer>().sharedMaterial = Material("Plataforma", new Color(0.3f, 0.5f, 0.8f));
        var rb = plat.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        plat.AddComponent<MovingPlatform>();
        Salvar(plat, "PlataformaMovel");

        // porta com dobradica (HingeJoint criado em runtime pelo HingeDoor)
        var porta = GameObject.CreatePrimitive(PrimitiveType.Cube);
        porta.name = "PortaHinge";
        porta.transform.localScale = new Vector3(2f, 3f, 0.2f);
        porta.GetComponent<Renderer>().sharedMaterial = Material("Porta", new Color(0.4f, 0.25f, 0.15f));
        porta.AddComponent<Rigidbody>();
        porta.AddComponent<HingeDoor>();
        Salvar(porta, "PortaHinge");
    }

    static void CriarItemExemplo()
    {
        const string caminho = "Assets/Prefab/Mecanicas/ItemChave.asset";
        if (AssetDatabase.LoadAssetAtPath<ItemData>(caminho) != null) return;
        var item = ScriptableObject.CreateInstance<ItemData>();
        item.id = "Chave1";
        item.displayName = "Chave";
        item.description = "Abre portas trancadas.";
        item.stackable = false;
        item.maxStack = 1;
        AssetDatabase.CreateAsset(item, caminho);
    }

    static void LigarNaCena(PhysicsMaterial semAtrito)
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            if (player.GetComponent<PlayerInteractor>() == null) player.AddComponent<PlayerInteractor>();
            if (player.GetComponent<PlayerInventory>() == null) player.AddComponent<PlayerInventory>();
            var capsula = player.GetComponent<CapsuleCollider>();
            if (capsula != null) capsula.sharedMaterial = semAtrito;
        }
        else Debug.LogWarning("Sem Player na cena " + EditorSceneManager.GetActiveScene().name);

        if (Object.FindFirstObjectByType<ObjectiveManager>() == null)
        {
            var go = new GameObject("Objetivos");
            go.AddComponent<ObjectiveManager>();
        }
    }

    static Material Material(string nome, Color cor)
    {
        string caminho = PastaMateriais + nome + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", cor);
        AssetDatabase.CreateAsset(m, caminho);
        return m;
    }

    static void Salvar(GameObject go, string nome)
    {
        PrefabUtility.SaveAsPrefabAsset(go, PastaPrefabs + nome + ".prefab");
        Object.DestroyImmediate(go);
    }
}
