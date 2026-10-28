using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// acelera o ataque do Skatista e mede a que altura ficam os pes do zumbi nas animacoes
public static class AtaqueEPes
{
    const string ControllerSkatista = "Assets/Animations/SkatistaControler.controller";

    public static void Medir()
    {
        var raiz = PrefabUtility.LoadPrefabContents("Assets/Prefab/Zumbi.prefab");
        var modelo = raiz.transform.Find("Modelo");
        var smr = modelo.GetComponentInChildren<SkinnedMeshRenderer>();
        var mesh = new Mesh();

        foreach (var nome in new[] { "Idle", "Walk", "Attack" })
        {
            AnimationClip clip = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/Animations/Zumbi/" + nome + ".fbx"))
                if (o is AnimationClip c && !c.name.StartsWith("__preview__")) clip = c;

            float menor = float.MaxValue;
            for (int i = 0; i <= 10; i++)
            {
                clip.SampleAnimation(modelo.gameObject, clip.length * i / 10f);
                smr.BakeMesh(mesh);
                var m = smr.transform.localToWorldMatrix;
                foreach (var v in mesh.vertices)
                {
                    float y = m.MultiplyPoint3x4(v).y;
                    if (y < menor) menor = y;
                }
            }
            Debug.Log("MEDIDA pe zumbi " + nome + " menorY=" + (menor - raiz.transform.position.y) + " (raiz y=" + raiz.transform.position.y + ")");
        }
        PrefabUtility.UnloadPrefabContents(raiz);
    }

    public static void AcelerarAtaque()
    {
        var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerSkatista);
        var sm = c.layers[0].stateMachine;
        foreach (var s in sm.states)
        {
            if (s.state.name != "Attack") continue;
            s.state.speed = 2.5f;
            foreach (var t in s.state.transitions)
            {
                t.hasExitTime = true;
                t.exitTime = 0.45f;
                t.duration = 0.05f;
            }
        }
        foreach (var t in sm.anyStateTransitions) t.duration = 0.05f;
        EditorUtility.SetDirty(c);
        AssetDatabase.SaveAssets();
        Debug.Log("Ataque do Skatista acelerado.");
    }
}
