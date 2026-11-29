using UnityEditor;
using UnityEngine;

public static class ZumbiSkins
{
    const string Pasta = "Assets/Prefab/zombie+3d+model/zombie+3d+model/";

    [MenuItem("Tools/Aplicar skins nos zumbis")]
    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        var modelo = AssetDatabase.LoadAssetAtPath<GameObject>(Pasta + "Zombie01.fbx");
        string[] prefabs = { "Assets/Prefab/Zumbi.prefab", "Assets/Prefab/Zumbi 1.prefab", "Assets/Prefab/Zumbi 2.prefab" };
        string[] texturas = { "Zombie01Texture.png", "Zombie01Texture_Amarelo.png", "Zombie01Texture_Roxo.png" };
        string[] nomes = { "ZumbiOriginal", "ZumbiAmarelo", "ZumbiRoxo" };

        for (int i = 0; i < prefabs.Length; i++)
        {
            var material = CriarMaterial("Assets/Materials/" + nomes[i] + ".mat", Pasta + texturas[i]);
            var raiz = PrefabUtility.LoadPrefabContents(prefabs[i]);

            var antigo = raiz.transform.Find("Modelo");
            if (antigo != null) Object.DestroyImmediate(antigo.gameObject);

            var capsula = raiz.GetComponent<MeshRenderer>();
            if (capsula != null) capsula.enabled = false;

            var filho = (GameObject)PrefabUtility.InstantiatePrefab(modelo);
            filho.name = "Modelo";
            filho.transform.SetParent(raiz.transform, false);
            filho.transform.localRotation = Quaternion.identity;

            foreach (var r in filho.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int m = 0; m < mats.Length; m++) mats[m] = material;
                r.sharedMaterials = mats;
            }

            // o modelo fica com ~3 de altura no mundo; a raiz tem escala Y = 2, entao compensa
            filho.transform.localScale = Vector3.one;
            filho.transform.localPosition = Vector3.zero;
            var limites = CalcularLimites(filho);
            float k = 3f / limites.size.y;
            float escalaRaizY = raiz.transform.localScale.y;
            filho.transform.localScale = new Vector3(k, k / escalaRaizY, k);
            limites = CalcularLimites(filho);
            float pesMundo = raiz.transform.position.y - 1f * escalaRaizY; // base da capsula
            float deslocamento = (pesMundo - limites.min.y) / escalaRaizY;
            filho.transform.localPosition = new Vector3(0f, deslocamento, 0f);

            // animacao passa para o modelo
            var animRaiz = raiz.GetComponent<Animator>();
            var animFilho = filho.GetComponent<Animator>();
            if (animRaiz != null && animFilho != null)
            {
                animFilho.runtimeAnimatorController = animRaiz.runtimeAnimatorController;
                animFilho.applyRootMotion = false;
                animRaiz.enabled = false;
            }

            PrefabUtility.SaveAsPrefabAsset(raiz, prefabs[i]);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("Skin aplicada: " + prefabs[i] + " -> " + nomes[i]);
        }
        AssetDatabase.SaveAssets();
    }

    static Material CriarMaterial(string caminho, string textura)
    {
        var existente = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (existente != null) return existente;
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(textura));
        material.SetColor("_BaseColor", Color.white);
        AssetDatabase.CreateAsset(material, caminho);
        return material;
    }

    static Bounds CalcularLimites(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}
