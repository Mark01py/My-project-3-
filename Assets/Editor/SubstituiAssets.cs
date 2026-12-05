using System.Collections.Generic; using System.Linq;
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI;

// Troca os modelos antigos (garrafa, vape, geladeira, lixeiras) pelos novos da Tripo e espalha plantas e placa.
// Os objetos antigos continuam na cena com os renderers desligados (colisores, scripts e Animators intactos).
public static class SubstituiAssets
{
    const string N = "Assets/Novos/";
    static GameObject Fbx(string id) { return AssetDatabase.LoadAssetAtPath<GameObject>(N + "tripo__" + id + ".fbx"); }

    static Material Mat(string nome, Material origem, Color cor, bool soCor)
    {
        string p = N + "Materiais/" + nome + ".mat";
        System.IO.Directory.CreateDirectory(N + "Materiais");
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null) { m = soCor ? new Material(Shader.Find("Universal Render Pipeline/Lit")) : new Material(origem); AssetDatabase.CreateAsset(m, p); }
        m.SetColor("_BaseColor", cor); if (soCor) { m.SetFloat("_Smoothness", 0.25f); m.SetFloat("_Metallic", 0f); }
        EditorUtility.SetDirty(m); return m;
    }

    static Material MatOrig(GameObject fbx) { return fbx.GetComponentInChildren<Renderer>().sharedMaterial; }
    static void Pinta(GameObject inst, Material m) { foreach (var r in inst.GetComponentsInChildren<Renderer>()) { var a = new Material[r.sharedMaterials.Length]; for (int i = 0; i < a.Length; i++) a[i] = m; r.sharedMaterials = a; } }

    static Bounds Mundo(IEnumerable<Renderer> rs) { Bounds b = default; bool ini = false; foreach (var r in rs) { if (!ini) { b = r.bounds; ini = true; } else b.Encapsulate(r.bounds); } return b; }

    static bool Pronto(Transform raiz) { foreach (Transform c in raiz) if (c.name.StartsWith("Novo_")) return true; return false; }

    // objeto apoiado no chao: mantem em pe, mesma altura, base e centro do antigo
    static GameObject AjustaChao(Transform raiz, GameObject fbx, Material mat)
    {
        if (Pronto(raiz)) return null;
        var antigos = raiz.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled).ToArray();
        if (antigos.Length == 0) { Debug.Log("SA sem renderer em " + raiz.name); return null; }
        var ob = Mundo(antigos);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx, raiz); inst.name = "Novo_" + fbx.name;
        inst.transform.rotation = fbx.transform.rotation; inst.transform.localScale = Vector3.one; inst.transform.position = raiz.position;
        var b1 = Mundo(inst.GetComponentsInChildren<Renderer>());
        inst.transform.localScale = Vector3.one * (ob.size.y / b1.size.y);
        var b2 = Mundo(inst.GetComponentsInChildren<Renderer>());
        inst.transform.position += new Vector3(ob.center.x - b2.center.x, ob.min.y - b2.min.y, ob.center.z - b2.center.z);
        if (mat != null) Pinta(inst, mat);
        foreach (var r in antigos) r.enabled = false;
        return inst;
    }

    // ajusta o BoxCollider do objeto ao novo modelo (raiz sem rotacao)
    static void CaixaColisor(Transform raiz, GameObject inst)
    {
        var b = Mundo(inst.GetComponentsInChildren<Renderer>());
        foreach (var mc in raiz.GetComponents<MeshCollider>()) mc.enabled = false;
        var bc = raiz.GetComponent<BoxCollider>(); if (bc == null) bc = raiz.gameObject.AddComponent<BoxCollider>();
        var s = raiz.lossyScale; bc.center = raiz.InverseTransformPoint(b.center); bc.size = new Vector3(b.size.x / Mathf.Abs(s.x), b.size.y / Mathf.Abs(s.y), b.size.z / Mathf.Abs(s.z));
    }

    // eixo mais longo da malha e o sentido da ponta fina (no espaco local da malha)
    static bool EixoMalha(Mesh m, out Vector3 dirFina, out float comp, out Vector3 centro)
    {
        dirFina = Vector3.up; comp = 1; centro = Vector3.zero;
        try
        {
            var b = m.bounds; int ax = 0; for (int i = 1; i < 3; i++) if (b.size[i] > b.size[ax]) ax = i;
            comp = b.size[ax]; centro = b.center; var v = m.vertices; float lo = b.min[ax], hi = b.max[ax];
            float rl = 0, rh = 0; int nl = 0, nh = 0;
            foreach (var p in v)
            {
                float t = p[ax]; Vector3 q = p - centro; q[ax] = 0; float r = q.magnitude;
                if (t < lo + 0.2f * comp) { rl += r; nl++; } else if (t > hi - 0.2f * comp) { rh += r; nh++; }
            }
            rl /= Mathf.Max(1, nl); rh /= Mathf.Max(1, nh);
            Vector3 e = Vector3.zero; e[ax] = rh < rl ? 1 : -1; dirFina = e; return true;
        }
        catch (System.Exception ex) { Debug.Log("SA malha ilegivel: " + ex.Message); return false; }
    }

    // item na mao: o novo modelo vira filho do renderer antigo, com eixo longo e ponta fina casados
    static GameObject AjustaMao(Transform raiz, GameObject fbx, Material mat)
    {
        if (Pronto(raiz)) return null;
        var antigos = raiz.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.enabled).ToArray();
        if (antigos.Length == 0) { Debug.Log("SA mao sem MeshRenderer em " + raiz.name); return null; }
        var alvo = antigos.OrderByDescending(r => r.bounds.size.sqrMagnitude).First();
        var mfA = alvo.GetComponent<MeshFilter>();
        var novoMesh = fbx.GetComponentInChildren<MeshFilter>().sharedMesh;
        Vector3 dA, cA, dN, cN; float lA, lN;
        if (!EixoMalha(mfA.sharedMesh, out dA, out lA, out cA) || !EixoMalha(novoMesh, out dN, out lN, out cN)) return null;
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx, alvo.transform); inst.name = "Novo_" + fbx.name;
        // o filho do FBX tem a malha; usa o transform do filho que carrega a malha
        var mfN = inst.GetComponentInChildren<MeshFilter>();
        inst.transform.localScale = Vector3.one; inst.transform.localPosition = Vector3.zero; inst.transform.localRotation = Quaternion.identity;
        // transformacao do filho-malha em relacao a inst (normalmente identidade)
        Quaternion qFilho = Quaternion.Inverse(inst.transform.rotation) * mfN.transform.rotation;
        float s = lA / (lN * mfN.transform.lossyScale.x / alvo.transform.lossyScale.x);
        Quaternion R = Quaternion.FromToRotation(qFilho * dN, dA);
        inst.transform.localRotation = R; inst.transform.localScale = Vector3.one * s;
        // centro da malha nova (no espaco da raiz do inst) cai no centro da malha antiga (espaco local do renderer antigo)
        Vector3 cNaInst = inst.transform.InverseTransformPoint(mfN.transform.TransformPoint(cN));
        inst.transform.localPosition = cA - R * (cNaInst * s);
        if (mat != null) Pinta(inst, mat);
        foreach (var r in raiz.GetComponentsInChildren<Renderer>(true)) if (!r.transform.IsChildOf(inst.transform)) r.enabled = false;
        Debug.Log("SA mao " + raiz.name + " longoAntigo=" + lA.ToString("F2") + " escala=" + s.ToString("F3"));
        return inst;
    }

    static Transform Acha(string caminho) { var go = GameObject.Find(caminho); return go != null ? go.transform : null; }

    static Transform AchaPorNome(string parteNome, System.Func<Transform, bool> filtro = null)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == parteNome && (filtro == null || filtro(t))) return t;
        return null;
    }

    public static void Rodar()
    {
        var garrafa = Fbx("abc4166"); var vapeA = Fbx("94b3fdf"); var gel = Fbx("04ee6ca");
        var lix = new[] { Fbx("1429c83"), Fbx("582955c") };
        var corLix = new[] { new Color(0.16f, 0.42f, 0.22f), new Color(0.22f, 0.30f, 0.48f) };
        var matVape = MatOrig(vapeA);
        var matVida = Mat("Essencia_vida", matVape, new Color(1f, 0.55f, 0.78f), false);
        var matVel = Mat("Essencia_velocidade", matVape, new Color(0.55f, 1f, 0.65f), false);
        var matForca = Mat("Essencia_forca", matVape, new Color(0.55f, 0.72f, 1f), false);
        var matLix = new[] { Mat("Lixeira_verde", null, corLix[0], true), Mat("Lixeira_azul", null, corLix[1], true) };
        var plantas = new[] { Fbx("9bdbea0"), Fbx("fb3ea2b") }; var placa = Fbx("7739410");

        foreach (var cena in new[] { "Scene 1", "Scene 2", "Scene 3" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + cena + ".unity", OpenSceneMode.Single);
            // limpa o que uma rodada anterior colocou (renderers antigos voltam a ligar para recalcular)
            foreach (var t0 in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToArray())
            {
                if (t0 == null || !t0.name.StartsWith("Novo_")) continue;
                if (t0.parent != null && t0.parent.name.StartsWith("Novo_")) continue; // aninhado: sai junto com o pai
                var topo = t0.parent;
                bool mao = t0.GetComponentInParent<PlayerHealth>() != null;
                if (mao) { for (var a = t0.parent; a != null && a.GetComponent<PlayerHealth>() == null; a = a.parent) if (a.name == "garrafa" || a.name == "vape") topo = a; }
                foreach (var r in topo.GetComponentsInChildren<Renderer>(true)) if (!r.name.StartsWith("Novo_") && r.GetComponentsInParent<Transform>(true).All(x => !x.name.StartsWith("Novo_"))) r.enabled = true;
                if (topo.name == "geladeiraa") { foreach (var bc in topo.GetComponents<BoxCollider>()) Object.DestroyImmediate(bc); foreach (var mc in topo.GetComponents<MeshCollider>()) mc.enabled = true; }
                Object.DestroyImmediate(t0.gameObject);
            }
            var dec = GameObject.Find("Decoracao_Tripo"); if (dec != null) Object.DestroyImmediate(dec);
            var raizes = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            // garrafa na mao e vape na mao
            foreach (var t in raizes)
            {
                if (t.name == "garrafa" && t.GetComponentInParent<PlayerHealth>() != null) AjustaMao(t, garrafa, null);
                if (t.name == "vape" && t.GetComponentInParent<PlayerHealth>() != null) AjustaMao(t, vapeA, null);
            }
            // essencias (coletaveis)
            foreach (var p in Object.FindObjectsByType<EssencePickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string n = p.name.ToLower(); var m = n.Contains("vida") ? matVida : n.Contains("veloc") ? matVel : matForca;
                var inst = AjustaChao(p.transform, vapeA, m); Debug.Log("SA essencia " + p.name + " " + (inst != null));
            }
            // geladeira
            foreach (var t in raizes) if (t.name == "geladeiraa") { var inst = AjustaChao(t, gel, null); if (inst != null) CaixaColisor(t, inst); }
            // lixeiras alternando
            int k = 0;
            foreach (var t in raizes.Where(x => x.name.StartsWith("lixeira") && x.parent != null && x.parent.name == "Lixeiras").OrderBy(x => x.name))
            { var inst = AjustaChao(t, lix[k % 2], matLix[k % 2]); if (inst != null) CaixaColisor(t, inst); k++; }

            // decoracao em pontos livres sobre a NavMesh
            if (GameObject.Find("Decoracao_Tripo") == null)
            {
                var pai = new GameObject("Decoracao_Tripo").transform; var rnd = new System.Random(7 + cena.Length * 31 + cena[cena.Length - 1]);
                var colocados = new List<Vector3>(); int plantasColocadas = 0; bool placaOk = false; int tent = 0;
                var player = Object.FindFirstObjectByType<PlayerMovement>().transform.position;
                while ((plantasColocadas < 6 || !placaOk) && tent++ < 4000)
                {
                    var pt = new Vector3(Mathf.Lerp(-62f, 30f, (float)rnd.NextDouble()), 1.048f, Mathf.Lerp(-30f, 36f, (float)rnd.NextDouble()));
                    NavMeshHit nh; if (!NavMesh.SamplePosition(pt, out nh, 1.0f, NavMesh.AllAreas) || (nh.position - pt).sqrMagnitude > 0.5f) continue;
                    if ((pt - player).magnitude < 10f) continue; if (colocados.Any(c => (c - pt).magnitude < 12f)) continue;
                    bool plac = !placaOk && plantasColocadas >= 3;
                    var half = plac ? new Vector3(3f, 3f, 1.2f) : new Vector3(1.4f, 3f, 1.4f);
                    if (Physics.CheckBox(pt + Vector3.up * 3.2f, half, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) continue;
                    if (!Physics.Raycast(pt + Vector3.up * 5, Vector3.down, out var hit, 10f, ~0, QueryTriggerInteraction.Ignore) || hit.point.y > 1.2f) continue;
                    var fbx = plac ? placa : plantas[plantasColocadas % 2];
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(fbx, pai); go.name = (plac ? "Placa_" : "Planta_") + colocados.Count;
                    float altura = plac ? 3.2f : 3.0f; go.transform.localScale = Vector3.one * altura;
                    go.transform.position = new Vector3(pt.x, hit.point.y, pt.z); go.transform.rotation = Quaternion.Euler(0, (float)rnd.NextDouble() * 360f, 0) * fbx.transform.rotation;
                    var bb = Mundo(go.GetComponentsInChildren<Renderer>()); var bc = go.AddComponent<BoxCollider>();
                    bc.center = go.transform.InverseTransformPoint(bb.center); bc.size = new Vector3(bb.size.x * 0.7f, bb.size.y, bb.size.z * 0.7f) / altura;
                    colocados.Add(pt); if (plac) placaOk = true; else plantasColocadas++;
                }
                Debug.Log("SA " + cena + " decoracao: plantas=" + plantasColocadas + " placa=" + placaOk + " tentativas=" + tent);
            }
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }
        AssetDatabase.SaveAssets();
        EditorApplication.Exit(0);
    }
}
