using System.IO;
using UnityEditor;
using UnityEngine;

// cria os prefabs de Fixed, Spring e Configurable Joint e monta o ragdoll (Character Joints) nos zumbis
public static class JointsSetup
{
    const string Pasta = "Assets/Prefab/Mecanicas/";
    const string PastaMat = "Assets/Materials/Mecanicas/";
    static readonly string[] Zumbis =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    public static void Aplicar()
    {
        Directory.CreateDirectory(Pasta);
        Directory.CreateDirectory(PastaMat);
        CriarBarreira();
        CriarPlataformaMola();
        CriarElevador();
        foreach (var z in Zumbis) MontarRagdoll(z);
        AssetDatabase.SaveAssets();
    }

    // ---------- Fixed Joint ----------
    static void CriarBarreira()
    {
        var raiz = new GameObject("BarreiraQuebravel");
        var mat = Material("Barreira", new Color(0.45f, 0.3f, 0.2f));
        const int colunas = 4, linhas = 3;
        Rigidbody[,] blocos = new Rigidbody[colunas, linhas];

        for (int x = 0; x < colunas; x++)
        {
            for (int y = 0; y < linhas; y++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = "Bloco_" + x + "_" + y;
                b.transform.SetParent(raiz.transform, false);
                b.transform.localScale = new Vector3(1f, 1f, 0.4f);
                b.transform.localPosition = new Vector3(x * 1.02f, 0.5f + y * 1.02f, 0f);
                b.GetComponent<Renderer>().sharedMaterial = mat;
                var rb = b.AddComponent<Rigidbody>();
                rb.mass = 2f;
                blocos[x, y] = rb;
            }
        }

        for (int x = 0; x < colunas; x++)
        {
            for (int y = 0; y < linhas; y++)
            {
                var j = blocos[x, y].gameObject.AddComponent<FixedJoint>();
                // ligacoes: bloco da esquerda, ou o de baixo; o canto inferior esquerdo fica preso ao mundo
                if (x > 0) j.connectedBody = blocos[x - 1, y];
                else if (y > 0) j.connectedBody = blocos[x, y - 1];
                j.breakForce = 350f;
                j.breakTorque = 350f;
                j.enableCollision = false;
            }
        }
        raiz.AddComponent<BreakableBarrier>();
        Salvar(raiz, "BarreiraQuebravel");
    }

    // ---------- Spring Joint ----------
    static void CriarPlataformaMola()
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
        p.name = "PlataformaMola";
        p.transform.localScale = new Vector3(3f, 0.3f, 3f);
        p.GetComponent<Renderer>().sharedMaterial = Material("PlataformaMola", new Color(0.2f, 0.7f, 0.4f));
        var rb = p.AddComponent<Rigidbody>();
        rb.mass = 5f;
        rb.linearDamping = 0.2f;
        p.AddComponent<SpringPlatform>();
        Salvar(p, "PlataformaMola");
    }

    // ---------- Configurable Joint ----------
    static void CriarElevador()
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
        p.name = "ElevadorFisico";
        p.transform.localScale = new Vector3(3f, 0.3f, 3f);
        p.GetComponent<Renderer>().sharedMaterial = Material("Elevador", new Color(0.8f, 0.5f, 0.1f));
        p.AddComponent<Rigidbody>();
        p.AddComponent<ConfigurableElevator>();
        Salvar(p, "ElevadorFisico");
    }

    // ---------- Character Joint ----------
    static void MontarRagdoll(string caminho)
    {
        var raiz = PrefabUtility.LoadPrefabContents(caminho);
        var modelo = raiz.transform.Find("Modelo");
        var animator = modelo != null ? modelo.GetComponent<Animator>() : null;
        if (animator == null || !animator.isHuman)
        {
            Debug.LogWarning("Sem Animator humanoide em " + caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            return;
        }

        // remove ragdoll anterior, se houver (idempotente)
        foreach (var j in modelo.GetComponentsInChildren<CharacterJoint>(true)) Object.DestroyImmediate(j);
        foreach (var rb in modelo.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
        foreach (var c in modelo.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);

        Transform B(HumanBodyBones osso) => animator.GetBoneTransform(osso);
        var hips = B(HumanBodyBones.Hips);
        var spine = B(HumanBodyBones.Spine);
        var chest = B(HumanBodyBones.UpperChest) != null ? B(HumanBodyBones.UpperChest) : (B(HumanBodyBones.Chest) != null ? B(HumanBodyBones.Chest) : spine);

        var rbHips = Parte(hips, B(HumanBodyBones.Spine), null, 0.55f, 3f);
        var rbSpine = Parte(spine, B(HumanBodyBones.Head), rbHips, 0.5f, 3f);
        var rbHead = Parte(B(HumanBodyBones.Head), null, rbSpine, 0f, 1f);

        var rbLUA = Parte(B(HumanBodyBones.LeftUpperArm), B(HumanBodyBones.LeftLowerArm), rbSpine, 0.22f, 1f);
        Parte(B(HumanBodyBones.LeftLowerArm), B(HumanBodyBones.LeftHand), rbLUA, 0.2f, 0.7f);
        var rbRUA = Parte(B(HumanBodyBones.RightUpperArm), B(HumanBodyBones.RightLowerArm), rbSpine, 0.22f, 1f);
        Parte(B(HumanBodyBones.RightLowerArm), B(HumanBodyBones.RightHand), rbRUA, 0.2f, 0.7f);

        var rbLUL = Parte(B(HumanBodyBones.LeftUpperLeg), B(HumanBodyBones.LeftLowerLeg), rbHips, 0.24f, 2f);
        Parte(B(HumanBodyBones.LeftLowerLeg), B(HumanBodyBones.LeftFoot), rbLUL, 0.2f, 1.5f);
        var rbRUL = Parte(B(HumanBodyBones.RightUpperLeg), B(HumanBodyBones.RightLowerLeg), rbHips, 0.24f, 2f);
        Parte(B(HumanBodyBones.RightLowerLeg), B(HumanBodyBones.RightFoot), rbRUL, 0.2f, 1.5f);

        if (raiz.GetComponent<EnemyRagdoll>() == null) raiz.AddComponent<EnemyRagdoll>();

        PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
        PrefabUtility.UnloadPrefabContents(raiz);
        Debug.Log("Ragdoll montado: " + caminho);
    }

    // cria Rigidbody + Collider (capsula no sentido do osso, ou esfera na cabeca) + CharacterJoint
    static Rigidbody Parte(Transform osso, Transform filho, Rigidbody pai, float raioRelativo, float massa)
    {
        var rb = osso.gameObject.AddComponent<Rigidbody>();
        rb.mass = massa;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.8f;
        rb.isKinematic = true;

        if (filho != null)
        {
            Vector3 v = osso.InverseTransformPoint(filho.position); // osso -> filho, no espaco local do osso
            int eixo = 0;
            if (Mathf.Abs(v.y) > Mathf.Abs(v[eixo])) eixo = 1;
            if (Mathf.Abs(v.z) > Mathf.Abs(v[eixo])) eixo = 2;
            float comprimento = Mathf.Abs(v[eixo]);

            var cap = osso.gameObject.AddComponent<CapsuleCollider>();
            cap.direction = eixo;
            cap.height = comprimento * 1.1f;
            cap.radius = comprimento * raioRelativo;
            cap.center = v * 0.5f;
            cap.enabled = false;
        }
        else
        {
            // cabeca: esfera um pouco acima do osso
            var esf = osso.gameObject.AddComponent<SphereCollider>();
            Vector3 acima = osso.InverseTransformDirection(Vector3.up);
            float raio = 0.25f / Mathf.Max(0.0001f, osso.lossyScale.x); // ~0.25 de raio em unidades de mundo
            esf.radius = raio;
            esf.center = acima * raio;
            esf.enabled = false;
        }

        if (pai != null)
        {
            var j = osso.gameObject.AddComponent<CharacterJoint>();
            j.connectedBody = pai;
            j.enableProjection = true;
            j.lowTwistLimit = new SoftJointLimit { limit = -25f };
            j.highTwistLimit = new SoftJointLimit { limit = 25f };
            j.swing1Limit = new SoftJointLimit { limit = 35f };
            j.swing2Limit = new SoftJointLimit { limit = 35f };
        }
        return rb;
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
        PrefabUtility.SaveAsPrefabAsset(go, Pasta + nome + ".prefab");
        Object.DestroyImmediate(go);
    }
}
