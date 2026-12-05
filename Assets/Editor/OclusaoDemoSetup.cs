using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering;

// Cena de demonstracao das tecnicas de oclusao: duas salas separadas por uma parede com uma porta.
// Sala da frente (camera) -> parede com vao -> porta (OcclusionPortal) -> sala de tras cheia de objetos.
// Fechada, a porta esconde a sala de tras; aberta, ela volta a ser desenhada. Metade dos objetos e dinamica
// (testa a Occlusion Area) e metade e estatica (testa o Occlusion Culling baked).
public static class OclusaoDemoSetup
{
    const string Caminho = "Assets/Scenes/OclusaoDemo.unity";

    public static void Gerar() { Montar(true); }
    public static void GerarAreaMenor() { Montar(true, true); }
    public static void GerarSemArea() { Montar(false); }

    static Material Mat(string nome, Color cor)
    {
        string p = "Assets/Materials/Demo_" + nome + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            m = new Material(sh); m.SetColor("_BaseColor", cor); AssetDatabase.CreateAsset(m, p);
        }
        return m;
    }

    static GameObject Cubo(string nome, Vector3 pos, Vector3 esc, Material m, bool estatico, Transform pai)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = nome; g.transform.SetParent(pai);
        g.transform.position = pos; g.transform.localScale = esc; g.GetComponent<Renderer>().sharedMaterial = m;
        if (estatico) GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic);
        return g;
    }

    static void Montar(bool comArea, bool menor = false)
    {
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cinza = Mat("Parede", new Color(0.75f, 0.75f, 0.78f)); var chao = Mat("Chao", new Color(0.35f, 0.37f, 0.4f));
        var azul = Mat("PropAzul", new Color(0.2f, 0.45f, 0.9f)); var vermelho = Mat("PropVermelho", new Color(0.9f, 0.25f, 0.2f));
        var porta = Mat("Porta", new Color(0.55f, 0.35f, 0.15f));

        var luz = new GameObject("Luz").AddComponent<Light>(); luz.type = LightType.Directional; luz.transform.rotation = Quaternion.Euler(50, -30, 0);
        var raiz = new GameObject("Cenario").transform;

        Cubo("Chao", new Vector3(0, -0.25f, 2), new Vector3(24, 0.5f, 30), chao, true, raiz);
        Cubo("Parede esquerda", new Vector3(-12, 2, 2), new Vector3(0.5f, 4, 30), cinza, true, raiz);
        Cubo("Parede direita", new Vector3(12, 2, 2), new Vector3(0.5f, 4, 30), cinza, true, raiz);
        Cubo("Parede fundo", new Vector3(0, 2, 17), new Vector3(24, 4, 0.5f), cinza, true, raiz);
        Cubo("Parede frente", new Vector3(0, 2, -13), new Vector3(24, 4, 0.5f), cinza, true, raiz);
        Cubo("Teto", new Vector3(0, 4.25f, 2), new Vector3(24, 0.5f, 30), cinza, true, raiz);
        // parede que divide as duas salas, com um vao de 3 m no meio
        Cubo("Divisoria esquerda", new Vector3(-6.75f, 2, 0), new Vector3(10.5f, 4, 0.5f), cinza, true, raiz);
        Cubo("Divisoria direita", new Vector3(6.75f, 2, 0), new Vector3(10.5f, 4, 0.5f), cinza, true, raiz);

        // a porta: nao estatica, com o OcclusionPortal preenchendo o vao
        var g = Cubo("Porta (OcclusionPortal)", new Vector3(0, 2, 0), new Vector3(3f, 4f, 0.4f), porta, false, raiz);
        Object.DestroyImmediate(g.GetComponent<BoxCollider>());
        g.AddComponent<OcclusionPortal>(); g.AddComponent<PortaDemo>();

        // sala de tras: grade de objetos (metade estatica, metade dinamica)
        var props = new GameObject("Objetos da sala de tras").transform;
        int i = 0;
        for (int x = -4; x <= 4; x++)
            for (int z = 0; z < 7; z++)
            {
                bool estatico = (i++ % 2 == 0);
                var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); s.name = (estatico ? "Esfera estatica " : "Esfera dinamica ") + i;
                s.transform.SetParent(props); s.transform.position = new Vector3(x * 2.4f, 1f, 3f + z * 2f); s.transform.localScale = Vector3.one * 1.4f;
                s.GetComponent<Renderer>().sharedMaterial = estatico ? azul : vermelho;
                if (estatico) GameObjectUtility.SetStaticEditorFlags(s, StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic);
            }

        var cam = new GameObject("Main Camera"); cam.tag = "MainCamera"; var c = cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>();
        c.useOcclusionCulling = true; c.fieldOfView = 70; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(0.1f, 0.1f, 0.12f);
        cam.transform.position = new Vector3(0, 1.7f, -10); cam.transform.rotation = Quaternion.identity;

        if (comArea)
        {
            var a = new GameObject("Area de Oclusao").AddComponent<OcclusionArea>(); if (menor) { a.center = new Vector3(0, 2, -6); a.size = new Vector3(26, 6, 14); } else { a.center = new Vector3(0, 2, 2); a.size = new Vector3(26, 6, 34); }
            var so = new SerializedObject(a); var v = so.FindProperty("m_IsViewVolume"); if (v != null) { v.boolValue = true; so.ApplyModifiedProperties(); }
        }

        StaticOcclusionCulling.smallestOccluder = 2f; StaticOcclusionCulling.smallestHole = 0.25f; StaticOcclusionCulling.backfaceThreshold = 100f;
        EditorSceneManager.SaveScene(cena, Caminho);
        bool ok = StaticOcclusionCulling.Compute();
        EditorSceneManager.SaveScene(cena, Caminho);
        AssetDatabase.SaveAssets();
        Debug.Log("ODEMO menor=" + menor + " area=" + comArea + " bake=" + ok + " objetos=" + props.childCount);
    }
}
