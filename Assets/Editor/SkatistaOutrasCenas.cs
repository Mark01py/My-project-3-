using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// copia da Scene 1 o Skatista (tamanho, posicao, materiais), a garrafa e o vape para as outras cenas
public static class SkatistaOutrasCenas
{
    const string Fbx = "Assets/Prefab/Skatista+Generico/Skatista+Generico/Skatista.fbx";
    const string Controller = "Assets/Animations/SkatistaControler.controller";
    static readonly string[] Destinos =
    {
        "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity",
        "Assets/Scenes/Scenes Test.unity",
    };

    struct Local { public Vector3 pos; public Quaternion rot; public Vector3 scale; }

    static Local Ler(Transform t) => new Local { pos = t.localPosition, rot = t.localRotation, scale = t.localScale };
    static void AplicarLocal(Transform t, Local l) { t.localPosition = l.pos; t.localRotation = l.rot; t.localScale = l.scale; }

    public static void Aplicar()
    {
        // 1) le a referencia na Scene 1
        EditorSceneManager.OpenScene("Assets/Scenes/Scene 1.unity", OpenSceneMode.Single);
        var player1 = GameObject.FindWithTag("Player");
        var skatista1 = FindEm(player1.transform, "Skatista");
        var garrafa1 = FindEm(player1.transform, "Garrafa");
        var vape1 = FindEm(player1.transform, "vape");
        var lSkatista = Ler(skatista1);
        var lGarrafa = Ler(garrafa1);
        var lVape = Ler(vape1);
        var materiais = skatista1.GetComponentsInChildren<Renderer>();
        var nomesMat = new System.Collections.Generic.Dictionary<string, Material[]>();
        foreach (var r in materiais) nomesMat[r.name] = r.sharedMaterials;
        Debug.Log("REF skatista pos=" + lSkatista.pos + " scale=" + lSkatista.scale + " garrafa pos=" + lGarrafa.pos + " vape pos=" + lVape.pos);

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);

        // 2) aplica nas demais
        foreach (var caminho in Destinos)
        {
            var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            var player = GameObject.FindWithTag("Player");
            if (player == null) { Debug.LogWarning("Sem Player em " + caminho); continue; }

            var existente = FindEm(player.transform, "Skatista");
            GameObject skatista;
            if (existente != null) skatista = existente.gameObject;
            else
            {
                skatista = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
                skatista.name = "Skatista";
                skatista.transform.SetParent(player.transform, false);
            }
            AplicarLocal(skatista.transform, lSkatista);

            foreach (var r in skatista.GetComponentsInChildren<Renderer>())
                if (nomesMat.TryGetValue(r.name, out var mats)) r.sharedMaterials = mats;

            var capsula = player.GetComponent<MeshRenderer>();
            if (capsula != null) capsula.enabled = false;

            var anim = skatista.GetComponent<Animator>();
            if (anim == null) anim = skatista.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Fbx))
                if (o is Avatar av && anim.avatar == null) anim.avatar = av;

            Equipar(anim, FindEm(player.transform, "Garrafa"), HumanBodyBones.RightHand, lGarrafa);
            Equipar(anim, FindEm(player.transform, "vape"), HumanBodyBones.LeftHand, lVape);

            // referencia de ataque: o PlayerAttack usa a garrafa do Player
            var ataque = player.GetComponent<PlayerAttack>();
            if (ataque != null && ataque.garrafa == null)
            {
                var g = FindEm(player.transform, "Garrafa");
                if (g != null) ataque.garrafa = g.GetComponent<Garrafa>();
            }

            foreach (var g in Object.FindObjectsByType<Garrafa>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var a = g.GetComponent<Animator>();
                if (a != null) a.enabled = false;
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("Skatista aplicado em " + caminho + " (humanoide=" + anim.isHuman + ")");
        }
        AssetDatabase.SaveAssets();
    }

    static void Equipar(Animator anim, Transform item, HumanBodyBones osso, Local local)
    {
        var mao = anim.GetBoneTransform(osso);
        if (item == null || mao == null)
        {
            Debug.LogWarning("Nao equipou " + osso + " (item=" + (item != null) + ", osso=" + (mao != null) + ")");
            return;
        }
        item.SetParent(mao, false);
        AplicarLocal(item, local);
    }

    static Transform FindEm(Transform raiz, string nome)
    {
        foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
            if (t.name == nome) return t;
        return null;
    }
}
